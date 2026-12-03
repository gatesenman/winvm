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
}
