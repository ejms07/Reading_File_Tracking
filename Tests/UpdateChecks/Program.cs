using System.Net;
using System.Net.Http;
using System.Text.Json;
using Reading_File_Tracking.Services;

static void Assert(bool condition, string message)
{
    if (!condition) throw new Exception(message);
}

static void Compare(string left, string right, int expected)
{
    var actual = Math.Sign(ReleaseVersion.Parse(left).CompareTo(ReleaseVersion.Parse(right)));
    Assert(actual == expected, $"{left} compared to {right}: expected {expected}, got {actual}");
}

Compare("v2.10.0", "2.9.9", 1);
Compare("v2.2.1", "2.2.1+build.123", 0);
Compare("2.2.1", "2.3.0", -1);
Compare("1.0.0", "1.0.0-rc.1", 1);
Compare("1.0.0-rc.10", "1.0.0-rc.2", 1);
Compare("1.0.0--1", "1.0.0-1", 1);
Compare("1.0.0-rc.1", "1.0.0-rc.1.1", -1);

foreach (var invalid in new[] { "v1.2", "1.2.3-01", "1.2.3+", "1.2.3.4" })
{
    try { ReleaseVersion.Parse(invalid); throw new Exception($"Accepted invalid version {invalid}"); }
    catch (InvalidOperationException) { }
}

static UpdateService Service(HttpStatusCode status, string body) =>
    new(new HttpClient(new FakeHandler(status, body)));

var available = await Service(HttpStatusCode.OK, """{"tag_name":"v2.10.0"}""").CheckAsync("2.9.0+build");
Assert(available.UpdateAvailable && available.InstalledVersion == "2.9.0", "New version was not reported.");
var current = await Service(HttpStatusCode.OK, """{"tag_name":"v2.2.1"}""").CheckAsync("2.2.1");
Assert(!current.UpdateAvailable, "Current version was incorrectly reported as an update.");
var newer = await Service(HttpStatusCode.OK, """{"tag_name":"v2.2.1"}""").CheckAsync("3.0.0");
Assert(!newer.UpdateAvailable, "An older release was reported as an update.");

try { await Service(HttpStatusCode.NotFound, "{}").CheckAsync("1.0.0"); throw new Exception("Missing release accepted."); }
catch (InvalidOperationException) { }
try { await Service(HttpStatusCode.Forbidden, "{}").CheckAsync("1.0.0"); throw new Exception("HTTP error accepted."); }
catch (HttpRequestException) { }
try { await Service(HttpStatusCode.OK, """{"tag_name":"nightly"}""").CheckAsync("1.0.0"); throw new Exception("Invalid release accepted."); }
catch (InvalidOperationException) { }
try { await Service(HttpStatusCode.OK, "{}").CheckAsync("1.0.0"); throw new Exception("Missing tag accepted."); }
catch (InvalidOperationException) { }
try { await Service(HttpStatusCode.OK, "{").CheckAsync("1.0.0"); throw new Exception("Invalid JSON accepted."); }
catch (JsonException) { }
try { await new UpdateService(new HttpClient(new FailingHandler())).CheckAsync("1.0.0"); throw new Exception("Network error accepted."); }
catch (HttpRequestException) { }

if (args.Contains("--live"))
{
    var live = await new UpdateService().CheckAsync("2.2.1");
    Console.WriteLine($"GitHub latest: {live.LatestTag}");
}

Console.WriteLine("Update checks passed.");

sealed class FakeHandler(HttpStatusCode status, string body) : HttpMessageHandler
{
    protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken) =>
        Task.FromResult(new HttpResponseMessage(status) { Content = new StringContent(body) });
}

sealed class FailingHandler : HttpMessageHandler
{
    protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken) =>
        throw new HttpRequestException("Network unavailable");
}
