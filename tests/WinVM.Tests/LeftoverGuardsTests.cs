using WinVM.Models;
using WinVM.Services;
using Xunit;

namespace WinVM.Tests;

public class LeftoverGuardsTests
{
    [Fact]
    public void ParseState_IgnoresCaseAndWhitespace()
    {
        Assert.Equal(VmState.Off, VmParser.ParseState("off"));
        Assert.Equal(VmState.Running, VmParser.ParseState("RUNNING"));
        Assert.Equal(VmState.Paused, VmParser.ParseState(" Paused "));
        Assert.Equal(VmState.Unknown, VmParser.ParseState("  "));
    }

    [Fact]
    public void ParseVmList_OutOfRangeDotNetDateDoesNotThrow()
    {
        var list = VmParser.ParseVmList("""{"Name":"Solo","State":"Off","CreationTime":"/Date(9999999999999999)/"}""");
        Assert.Single(list);
        Assert.Equal("Solo", list[0].Name);
        Assert.Null(list[0].CreationTime);
    }

    [Fact]
    public void FormatUptime_HugeValueDoesNotThrow()
    {
        var s = VmInfo.FormatUptime(long.MaxValue);
        Assert.False(string.IsNullOrWhiteSpace(s));
        Assert.NotEqual("—", s);
    }

    [Fact]
    public void FormatBytes_ShowsKiBOrBytesBelowOneMiB()
    {
        Assert.Equal("512 B", VmInfo.FormatBytes(512));
        Assert.Equal("512 KiB", VmInfo.FormatBytes(512 * 1024));
        Assert.Contains("GiB", VmInfo.FormatBytes(4L << 30));
    }

    [Fact]
    public void ParseSums_MatchesFilenamesCaseInsensitively()
    {
        const string text = "0123456789abcdef0123456789abcdef0123456789abcdef0123456789abcdef  Ubuntu-26.04-desktop-amd64.iso";
        var map = IsoCatalog.ParseSums(text);
        Assert.True(map.TryGetValue("ubuntu-26.04-desktop-amd64.iso", out var hash));
        Assert.Equal(64, hash.Length);
    }
}
