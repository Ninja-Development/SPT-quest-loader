using QuestLoader.Core;
using Xunit;

public class MapTests
{
    private static void Near(ImagePoint p, double u, double v)
    {
        Assert.Equal(u, p.U, 6);
        Assert.Equal(v, p.V, 6);
    }

    [Fact]
    public void Half_turn_puts_the_largest_x_on_the_left_and_smallest_z_on_top()
    {
        var customs = MapCatalog.Find("bigmap")!;
        Near(customs.Project(new WorldPoint(698, -307)), 0, 0);
        Near(customs.Project(new WorldPoint(-372, 237)), 1, 1);
        Near(customs.Project(new WorldPoint(163, -35)), 0.5, 0.5);
    }

    [Fact]
    public void Quarter_turn_swaps_the_axes()
    {
        // At 90 degrees, picture right is falling z and picture up is rising x.
        var factory = MapCatalog.Find("factory4_day")!;
        Near(factory.Project(new WorldPoint(77, 67.4)), 0, 0);
        Near(factory.Project(new WorldPoint(-65.5, -64.5)), 1, 1);
    }

    [Fact]
    public void Points_outside_the_picture_are_reported()
    {
        Assert.False(MapCatalog.Find("bigmap")!.Project(new WorldPoint(5000, 0)).IsOnImage);
    }

    [Fact]
    public void Unknown_maps_have_no_picture() => Assert.Null(MapCatalog.Find("laboratory"));

    [Fact]
    public void Every_location_id_resolves()
    {
        foreach (var id in MapCatalog.LocationIds) Assert.NotNull(MapCatalog.Find(id));
    }
}
