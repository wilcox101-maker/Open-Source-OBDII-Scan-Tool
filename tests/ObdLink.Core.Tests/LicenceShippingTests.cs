using Xunit;

namespace ObdLink.Core.Tests;

/// <summary>
/// v0.23.21: the project is GPL-3.0-or-later (maintainer's decision, 2026-12-08) and pseudonymous. The About box says so and
/// names no person; every published download carries LICENSE and THIRD-PARTY-NOTICES.md (GPL-3.0 and the Apache-2.0 / MIT
/// notices must travel with the binaries).
/// </summary>
public class LicenceShippingTests
{
    private static string Root()
    {
        var d = new DirectoryInfo(AppContext.BaseDirectory);
        while (d is not null && !File.Exists(Path.Combine(d.FullName, "ObdLink.sln"))) d = d.Parent;
        return d!.FullName;
    }

    private static string AboutLine()
    {
        var src = File.ReadAllText(Path.Combine(Root(), "src", "ObdLink.App", "MainViewModel.cs"));
        return src.Split('\n').Single(l => l.Contains("public string AboutText =>"));
    }

    [Fact]
    public void About_box_states_GPL_and_names_only_the_pseudonym()
    {
        var about = AboutLine();
        Assert.Contains("GPL-3.0-or-later", about);
        Assert.DoesNotContain("PolyForm", about);
        Assert.DoesNotContain("Noncommercial", about);
        Assert.Contains("wilcox101-maker", about);
        Assert.DoesNotContain("Wilcox", about.Replace("wilcox101-maker", ""), StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public void Licence_files_exist_and_LICENSE_is_GPL3()
    {
        Assert.Contains("GNU GENERAL PUBLIC LICENSE", File.ReadAllText(Path.Combine(Root(), "LICENSE")));
        Assert.Contains("Version 3", File.ReadAllText(Path.Combine(Root(), "LICENSE")));
        Assert.True(File.Exists(Path.Combine(Root(), "THIRD-PARTY-NOTICES.md")));
    }

    [Fact]
    public void Every_published_download_gets_LICENSE_and_notices_before_the_checksums()
    {
        var ci = File.ReadAllText(Path.Combine(Root(), ".github", "workflows", "ci.yml"));
        var publishDirs = System.Text.RegularExpressions.Regex.Matches(ci, @"dotnet publish .*? -o (publish/[\w-]+)")
            .Select(m => m.Groups[1].Value).Distinct().ToList();
        Assert.NotEmpty(publishDirs);
        var copy = ci.IndexOf("Copy-Item -Path LICENSE, THIRD-PARTY-NOTICES.md", StringComparison.Ordinal);
        Assert.True(copy > 0, "ci.yml must copy LICENSE and THIRD-PARTY-NOTICES.md into the publish folders");
        var copyLoop = ci[..copy];
        copyLoop = copyLoop[copyLoop.LastIndexOf("foreach", StringComparison.Ordinal)..];
        foreach (var d in publishDirs) Assert.Contains($"'{d}'", copyLoop);
        Assert.True(copy < ci.IndexOf("SHA256SUMS.txt", StringComparison.Ordinal), "copy before the checksums, so they cover the licence files");
        Assert.True(copy > ci.LastIndexOf("dotnet publish", StringComparison.Ordinal), "copy after the last publish");
    }
}
