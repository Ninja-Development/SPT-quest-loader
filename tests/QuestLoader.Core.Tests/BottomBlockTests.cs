using QuestLoader.Core;
using Xunit;

public class BottomBlockTests
{
    [Theory]
    [InlineData("laboratory")]
    [InlineData("labyrinth")]
    [InlineData("icebreaker")]
    [InlineData("some_future_map")]
    public void Maps_without_a_picture_show_text(string locationId)
    {
        var block = BottomBlock.For(locationId);
        Assert.Null(block.Map);
        Assert.Equal("No map found", block.Message);
    }

    [Fact]
    public void Maps_with_a_picture_show_it()
    {
        var block = BottomBlock.For("bigmap");
        Assert.NotNull(block.Map);
        Assert.Null(block.Message);
    }
}
