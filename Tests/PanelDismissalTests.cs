using System.Drawing;
using Xunit;

namespace TrayLoom;

public class PanelDismissalTests
{
    readonly PanelDismissal state = new();
    readonly Rectangle panel = new(1312, 432, 600, 700);
    readonly Rectangle icon = new(1528, 1140, 40, 60);
    readonly Point inside = new(1548, 1100);
    readonly Point outside = new(1000, 800);

    [Fact]
    public void SlowCrossingThenExit()
    {
        state.FromIcon(icon);
        Assert.False(state.ShouldHide(0, 100, panel, new(1548, 1170), false));
        Assert.False(state.ShouldHide(150, 100, panel, new(1548, 1138), false));
        Assert.False(state.ShouldHide(3000, 100, panel, new(1548, 1134), false));
        Assert.False(state.ShouldHide(4000, 100, panel, inside, false));
        Assert.False(state.ShouldHide(4100, 100, panel, new(1548, 1134), false));
        Assert.True(state.ShouldHide(4200, 100, panel, new(1548, 1134), false));
    }

    [Fact]
    public void LeavingIconInWrongDirectionStartsDelay()
    {
        state.FromIcon(icon);
        Assert.False(state.ShouldHide(0, 500, panel, outside, false));
        Assert.False(state.ShouldHide(499, 500, panel, outside, false));
        Assert.True(state.ShouldHide(500, 500, panel, outside, false));
    }

    [Fact]
    public void KeyboardOpenWaitsForEntryAndReturnCancels()
    {
        Assert.False(state.ShouldHide(0, 500, panel, outside, false));
        Assert.False(state.ShouldHide(8000, 500, panel, outside, false));
        Assert.False(state.ShouldHide(8100, 500, panel, inside, false));
        Assert.False(state.ShouldHide(8200, 500, panel, outside, false));
        Assert.False(state.ShouldHide(8500, 500, panel, inside, false));
        Assert.False(state.ShouldHide(8800, 500, panel, outside, false));
        Assert.True(state.ShouldHide(9300, 500, panel, outside, false));
        state.Reset();
        Assert.False(state.ShouldHide(11000, 500, panel, outside, false));
    }

    [Fact]
    public void ModalAndCaptureCancelCountdown()
    {
        state.FromIcon(icon);
        Assert.False(state.ShouldHide(0, 200, panel, outside, false));
        Assert.False(state.ShouldHide(1000, 200, panel, outside, true));
        Assert.False(state.ShouldHide(1100, 200, panel, outside, false));
        Assert.True(state.ShouldHide(1300, 200, panel, outside, false));
    }

    [Fact]
    public void SidePassageOnLeftMonitor()
    {
        state.FromIcon(new(-300, 600, 40, 40));
        var left = new Rectangle(-1000, 300, 600, 500);
        Assert.False(state.ShouldHide(0, 100, left, new(-320, 620), false));
        Assert.False(state.ShouldHide(500, 100, left, new(-350, 620), false));
        Assert.False(state.ShouldHide(900, 100, left, new(-420, 620), false));
    }
}
