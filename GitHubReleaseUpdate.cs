// Copyright © 2026 gaosichun540（ken · https://x.com/gaosichun540）
using System;
using System.Linq;
using System.Net.Http;
using System.Text.Json;
using System.Threading.Tasks;

namespace Gatesenman.Shared
{
    public sealed class UpdateCheckResult
    {
        public bool Ok { get; set; }
        public string Current { get; set; } = "";
        public string? Latest { get; set; }
        public bool Available { get; set; }
        public string Message { get; set; } = "";
        public string? ReleaseUrl { get; set; }
        public string? DownloadUrl { get; set; }
        public string? AssetName { get; set; }
    }

    public static class GitHubReleaseUpdate
    {
        public const string Copyright = "Copyright © 2026 gaosichun540（ken · https://x.com/gaosichun540）";

        public static string NormalizeVersion(string v)
        {
            v = (v ?? "").Trim();
            if (v.StartsWith("v", StringComparison.OrdinalIgnoreCase)) v = v.Substring(1);
            var cut = v.Split(new[] { '+', '-' }, 2)[0];
            return cut.Trim();
        }

        public static int CompareVersions(string a, string b)
        {
            var pa = NormalizeVersion(a).Split('.').Select(x => int.TryParse(x, out var n) ? n : 0).ToArray();
            var pb = NormalizeVersion(b).Split('.').Select(x => int.TryParse(x, out var n) ? n : 0).ToArray();
            var nmax = Math.Max(pa.Length, pb.Length);
            for (var i = 0; i < nmax; i++)
            {
                var x = i < pa.Length ? pa[i] : 0;
                var y = i < pb.Length ? pb[i] : 0;
                if (x != y) return x > y ? 1 : -1;
            }
            return 0;
        }

        public static async Task<UpdateCheckResult> CheckForUpdateAsync(string owner, string repo, string currentVersion)
        {
            var current = NormalizeVersion(currentVersion);
            try
            {
                using var http = new HttpClient();
                http.DefaultRequestHeaders.UserAgent.ParseAdd(repo + "-update-check");
                http.DefaultRequestHeaders.Accept.ParseAdd("application/vnd.github+json");
                var url = $"https://api.github.com/repos/{owner}/{repo}/releases/latest";
                using var resp = await http.GetAsync(url);
                if ((int)resp.StatusCode == 404)
                    return new UpdateCheckResult { Ok = false, Current = current, Available = false, Message = "尚未发布 GitHub Release" };
                if (!resp.IsSuccessStatusCode)
                    return new UpdateCheckResult { Ok = false, Current = current, Available = false, Message = $"检查更新失败：HTTP {(int)resp.StatusCode}" };
                await using var stream = await resp.Content.ReadAsStreamAsync();
                using var doc = await JsonDocument.ParseAsync(stream);
                var root = doc.RootElement;
                var latest = NormalizeVersion(root.TryGetProperty("tag_name", out var tag) ? tag.GetString() ?? "" : "");
                if (string.IsNullOrEmpty(latest))
                    return new UpdateCheckResult { Ok = false, Current = current, Available = false, Message = "最新 Release 缺少版本号" };
                var available = CompareVersions(latest, current) > 0;
                string? download = null, assetName = null;
                if (root.TryGetProperty("assets", out var assets) && assets.ValueKind == JsonValueKind.Array)
                {
                    foreach (var a in assets.EnumerateArray())
                    {
                        var name = a.TryGetProperty("name", out var n) ? (n.GetString() ?? "") : "";
                        var lower = name.ToLowerInvariant();
                        if (lower.EndsWith(".exe") || lower.EndsWith(".msi"))
                        {
                            assetName = name;
                            download = a.TryGetProperty("browser_download_url", out var u) ? u.GetString() : null;
                            if (lower.Contains("setup") || lower.Contains("installer")) break;
                        }
                    }
                }
                return new UpdateCheckResult
                {
                    Ok = true,
                    Current = current,
                    Latest = latest,
                    Available = available,
                    ReleaseUrl = root.TryGetProperty("html_url", out var html) ? html.GetString() : null,
                    DownloadUrl = download,
                    AssetName = assetName,
                    Message = available ? $"发现新版本 {latest}（当前 {current}）" : $"已是最新版本（{current}）"
                };
            }
            catch (Exception ex)
            {
                return new UpdateCheckResult { Ok = false, Current = current, Available = false, Message = "检查更新失败：" + ex.Message };
            }
        }
    }
}
