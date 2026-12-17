using QuestLoader.Core;
using Xunit;

public class ShortcutHintTests
{
    [Fact]
    public void Names_the_shortcut() => Assert.Equal(
        "Press Ctrl + Shift + Z in raid to see this list at any time.",
        ShortcutHint.For(ShortcutHint.DefaultShortcut));
}
