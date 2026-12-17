using QuestLoader.Core;
using Xunit;

public class ExtractMarkersTests
{
    [Fact]
    public void Places_extracts_and_keeps_outside_ones_on_the_edge()
    {
        var markers = ExtractMarkers.For(MapCatalog.Find("bigmap")!, new[]
        {
            new Extract("Middle", new WorldPoint(163, -35)),
            new Extract("Outside", new WorldPoint(5000, -35)),
        });

        Assert.Equal(2, markers.Count);
        Assert.Equal(0.5, markers[0].Position.U, 6);
        Assert.Equal(0, markers[1].Position.U, 6);
        Assert.Equal(0.5, markers[1].Position.V, 6);
    }
}
