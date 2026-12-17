using QuestLoader.Core;
using Xunit;

public class RaidViewTests
{
    [Fact]
    public void Shortcut_opens_and_closes_on_the_task_tab()
    {
        var view = new RaidView();
        view.PressShortcut();
        Assert.True(view.IsOpen);
        Assert.Equal(RaidTab.Tasks, view.Tab);
        view.PressShortcut();
        Assert.False(view.IsOpen);
    }

    [Fact]
    public void Escape_closes_and_is_only_used_up_while_open()
    {
        var view = new RaidView();
        Assert.False(view.PressEscape());
        view.PressShortcut();
        Assert.True(view.PressEscape());
        Assert.False(view.IsOpen);
    }

    [Fact]
    public void Reopens_on_the_last_tab()
    {
        var view = new RaidView();
        view.PressShortcut();
        view.Tab = RaidTab.Map;
        view.PressEscape();
        view.PressShortcut();
        Assert.Equal(RaidTab.Map, view.Tab);
    }
}
