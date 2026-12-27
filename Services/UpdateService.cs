using System.Net;
using System.Net.Http;
using System.Numerics;
using System.Reflection;
using System.Text.Json;
using System.Text.RegularExpressions;

namespace Reading_File_Tracking.Services
{
    internal sealed class UpdateService
    {
        internal const string ReleasesUrl = "https://github.com/ejms07/Reading_File_Tracking/releases/latest";
        private const string ApiUrl = "https://api.github.com/repos/ejms07/Reading_File_Tracking/releases/latest";
        private static readonly HttpClient Client = CreateClient();
        private readonly HttpClient _client;

        internal UpdateService(HttpClient? client = null) => _client = client ?? Client;

        internal static string InstalledVersion =>
            typeof(UpdateService).Assembly.GetCustomAttribute<AssemblyInformationalVersionAttribute>()?.InformationalVersion
            ?? throw new InvalidOperationException("The installed application version is unavailable.");

        internal static string? InstalledBuildId => typeof(UpdateService).Assembly
            .GetCustomAttributes<AssemblyMetadataAttribute>()
            .FirstOrDefault(attribute => attribute.Key == "PortableBuildId")?.Value;

        internal async Task<UpdateResult> CheckAsync(string installedVersion, string? installedBuildId = null)
        {
            var installed = ReleaseVersion.Parse(installedVersion);
            using var response = await _client.GetAsync(ApiUrl);
            if (response.StatusCode == HttpStatusCode.NotFound)
                throw new InvalidOperationException("GitHub did not find a published release.");
            response.EnsureSuccessStatusCode();

            using var json = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
            if (!json.RootElement.TryGetProperty("tag_name", out var tag) || tag.ValueKind != JsonValueKind.String)
                throw new InvalidOperationException("GitHub returned a release without a version tag.");
            var latestTag = tag.GetString()!;
            if (latestTag == "portable-master")
            {
                var body = json.RootElement.TryGetProperty("body", out var bodyValue) && bodyValue.ValueKind == JsonValueKind.String
                    ? bodyValue.GetString() : null;
                var match = Regex.Match(body ?? "", @"(?m)^Portable build ID: ([0-9]+\.[0-9]+)\r?$", RegexOptions.CultureInvariant);
                var portableStatus = !match.Success || string.IsNullOrEmpty(installedBuildId) ? UpdateStatus.PortableBuild
                    : match.Groups[1].Value == installedBuildId ? UpdateStatus.Current : UpdateStatus.DifferentBuild;
                return new UpdateResult(installedVersion.Split('+')[0], latestTag, portableStatus);
            }

            var latest = ReleaseVersion.Parse(latestTag);
            var status = latest.CompareTo(installed) > 0 ? UpdateStatus.Available : UpdateStatus.Current;
            return new UpdateResult(installedVersion.Split('+')[0], latestTag, status);
        }

        private static HttpClient CreateClient()
        {
            var client = new HttpClient { Timeout = TimeSpan.FromSeconds(15) };
            client.DefaultRequestHeaders.UserAgent.ParseAdd("ReadingFileTracker-UpdateCheck");
            client.DefaultRequestHeaders.Accept.ParseAdd("application/vnd.github+json");
            return client;
        }
    }

    internal enum UpdateStatus { Available, Current, DifferentBuild, PortableBuild }

    internal record UpdateResult(string InstalledVersion, string LatestTag, UpdateStatus Status);

    internal sealed class ReleaseVersion : IComparable<ReleaseVersion>
    {
        private static readonly Regex Pattern = new(
            @"^v?(0|[1-9][0-9]*)\.(0|[1-9][0-9]*)\.(0|[1-9][0-9]*)(?:-([0-9A-Za-z-]+(?:\.[0-9A-Za-z-]+)*))?(?:\+[0-9A-Za-z-]+(?:\.[0-9A-Za-z-]+)*)?$",
            RegexOptions.CultureInvariant);
        private readonly BigInteger[] _numbers;
        private readonly string[]? _prerelease;

        private ReleaseVersion(BigInteger[] numbers, string[]? prerelease) =>
            (_numbers, _prerelease) = (numbers, prerelease);

        internal static ReleaseVersion Parse(string value)
        {
            var match = Pattern.Match(value);
            if (!match.Success)
                throw new InvalidOperationException($"Version '{value}' is not a supported semantic version.");
            var prerelease = match.Groups[4].Success ? match.Groups[4].Value.Split('.') : null;
            if (prerelease != null && prerelease.Any(part =>
                part.Length > 1 && part[0] == '0' && part.All(char.IsAsciiDigit)))
                throw new InvalidOperationException($"Version '{value}' is not a supported semantic version.");
            return new ReleaseVersion(
                Enumerable.Range(1, 3).Select(i => BigInteger.Parse(match.Groups[i].Value)).ToArray(), prerelease);
        }

        public int CompareTo(ReleaseVersion? other)
        {
            if (other is null) return 1;
            for (var i = 0; i < _numbers.Length; i++)
            {
                var comparison = _numbers[i].CompareTo(other._numbers[i]);
                if (comparison != 0) return comparison;
            }
            if (_prerelease is null) return other._prerelease is null ? 0 : 1;
            if (other._prerelease is null) return -1;
            for (var i = 0; i < Math.Min(_prerelease.Length, other._prerelease.Length); i++)
            {
                var leftNumeric = _prerelease[i].All(char.IsAsciiDigit);
                var rightNumeric = other._prerelease[i].All(char.IsAsciiDigit);
                var left = leftNumeric ? BigInteger.Parse(_prerelease[i]) : BigInteger.Zero;
                var right = rightNumeric ? BigInteger.Parse(other._prerelease[i]) : BigInteger.Zero;
                var comparison = leftNumeric && rightNumeric ? left.CompareTo(right)
                    : leftNumeric ? -1 : rightNumeric ? 1
                    : string.CompareOrdinal(_prerelease[i], other._prerelease[i]);
                if (comparison != 0) return comparison;
            }
            return _prerelease.Length.CompareTo(other._prerelease.Length);
        }
    }
}
