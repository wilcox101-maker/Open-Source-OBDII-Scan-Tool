using Xunit;

namespace ObdLink.Core.Tests;

/// <summary>
/// GPL-3.0-or-later since #89: the About box states the licence and doesn't name the owner (the project is pseudonymous,
/// wilcox101-maker), and every CI zip carries LICENSE + THIRD-PARTY-NOTICES.md next to the binaries.
/// </summary>
public class LicenceShippingTests
{
    private static string RepoRoot([System.Runtime.CompilerServices.CallerFilePath] string f = "") => Path.GetFullPath(Path.Combine(Path.GetDirectoryName(f)!, "..", ".."));

    private static string AboutLine()
    {
        var line = File.ReadLines(Path.Combine(RepoRoot(), "src", "ObdLink.App", "MainViewModel.cs")).Single(l => l.Contains("public string AboutText =>"));
        return line;
    }

    [Fact]
    public void AboutBox_StatesGpl_AndNoOtherLicence()
    {
        var about = AboutLine();
        Assert.Contains("License: GPL-3.0-or-later", about);
        Assert.DoesNotContain("PolyForm", about);
        Assert.DoesNotContain("MIT", about);
    }

    [Fact]
    public void AboutBox_DoesNotNameTheOwner()
    {
        var about = AboutLine();
        Assert.DoesNotContain("Wilcox", about.Replace("wilcox101-maker", ""), StringComparison.OrdinalIgnoreCase);
        Assert.Contains("wilcox101-maker", about);
    }

    [Fact]
    public void Ci_CopiesLicenceFilesIntoEveryPublishFolder_BeforeChecksums()
    {
        var root = RepoRoot();
        Assert.True(File.Exists(Path.Combine(root, "LICENSE")));
        Assert.True(File.Exists(Path.Combine(root, "THIRD-PARTY-NOTICES.md")));
        var ci = File.ReadAllText(Path.Combine(root, ".github", "workflows", "ci.yml"));
        int copy = ci.IndexOf("Copy-Item LICENSE, THIRD-PARTY-NOTICES.md", StringComparison.Ordinal);
        Assert.True(copy > 0, "ci.yml doesn't copy LICENSE + THIRD-PARTY-NOTICES.md");
        var loop = ci.LastIndexOf("foreach ($d in ", copy, StringComparison.Ordinal);
        var dirs = ci[loop..copy];
        foreach (var d in new[] { "publish/win-x64", "publish/obdcli-win-x64", "publish/obdcli-win-x86" }) Assert.Contains($"'{d}'", dirs);
        Assert.True(copy < ci.IndexOf("SHA-256 checksums", StringComparison.Ordinal), "copy must run before the checksum step so SHA256SUMS.txt covers the licence files");
        // Every uploaded publish folder is one of the three above.
        foreach (System.Text.RegularExpressions.Match m in System.Text.RegularExpressions.Regex.Matches(ci, @"path: (publish/[\w-]+)"))
            Assert.Contains($"'{m.Groups[1].Value}'", dirs);
    }
}
