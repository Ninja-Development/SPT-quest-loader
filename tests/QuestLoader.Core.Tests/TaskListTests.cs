using System.Linq;
using QuestLoader.Core;
using Xunit;

public class TaskListTests
{
    private static ActiveTask Task(string name, string location) =>
        new ActiveTask(name, location, "", new Objective[0]);

    private static string[] Names(string location, params ActiveTask[] tasks) =>
        TaskList.For(tasks, location).Select(t => t.Name).ToArray();

    [Fact]
    public void This_maps_tasks_come_first_then_anywhere_tasks()
    {
        var names = Names("bigmap",
            Task("A anywhere", "any"), Task("C customs", "bigmap"),
            Task("B customs", "bigmap"), Task("Woods only", "Woods"));
        Assert.Equal(new[] { "B customs", "C customs", "A anywhere" }, names);
    }

    [Theory]
    [InlineData("factory4_day", "factory4_night")]
    [InlineData("Sandbox", "Sandbox_high")]
    public void Both_ids_of_a_map_match(string taskLocation, string raidLocation) =>
        Assert.Single(Names(raidLocation, Task("t", taskLocation)));

    [Fact]
    public void Only_anywhere_tasks_are_tagged()
    {
        Assert.Equal("Any map", Task("t", "any").Tag);
        Assert.Null(Task("t", "bigmap").Tag);
    }

    [Fact]
    public void Tasks_start_closed() => Assert.False(Task("t", "any").Expanded);
}
