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
Assert(available.Status == UpdateStatus.Available && available.InstalledVersion == "2.9.0", "New version was not reported.");
var version222 = Service(HttpStatusCode.OK, """{"tag_name":"v2.2.2"}""");
Assert((await version222.CheckAsync("2.2.1")).Status == UpdateStatus.Available, "Version 2.2.2 was not reported as an update.");
Assert((await version222.CheckAsync("2.2.2")).Status == UpdateStatus.Current, "Version 2.2.2 was not reported as current.");
var current = await Service(HttpStatusCode.OK, """{"tag_name":"v2.2.1"}""").CheckAsync("2.2.1");
Assert(current.Status == UpdateStatus.Current, "Current version was incorrectly reported as an update.");
var newer = await Service(HttpStatusCode.OK, """{"tag_name":"v2.2.1"}""").CheckAsync("3.0.0");
Assert(newer.Status == UpdateStatus.Current, "An older release was reported as an update.");
var portable = await Service(HttpStatusCode.OK, """{"tag_name":"portable-master"}""").CheckAsync("2.2.1+build");
Assert(portable.Status == UpdateStatus.PortableBuild && portable.LatestTag == "portable-master" && portable.InstalledVersion == "2.2.1", "Missing portable build information was not reported.");
var rolling = Service(HttpStatusCode.OK, """{"tag_name":"portable-master","body":"Portable Windows builds.\n\nPortable build ID: 12345.2\nCommit: abc"}""");
Assert((await rolling.CheckAsync("2.2.1", "12345.2")).Status == UpdateStatus.Current, "Matching portable build was not reported as current.");
Assert((await rolling.CheckAsync("2.2.1", "12345.1")).Status == UpdateStatus.DifferentBuild, "Different portable build was not reported.");
Assert((await rolling.CheckAsync("2.2.1")).Status == UpdateStatus.PortableBuild, "Missing installed build ID was not reported.");
var invalidBuild = Service(HttpStatusCode.OK, """{"tag_name":"portable-master","body":"Portable build ID: 12345.2 extra"}""");
Assert((await invalidBuild.CheckAsync("2.2.1", "12345.2")).Status == UpdateStatus.PortableBuild, "Malformed release build ID was accepted.");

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
