namespace QuestLoader.Core
{
    /// <summary>The line on the loading screen that tells the player how to open the task list in raid.</summary>
    public static class ShortcutHint
    {
        public const string DefaultShortcut = "Ctrl + Shift + Z";

        public static string For(string shortcut) => $"Press {shortcut} in raid to see this list at any time.";
    }
}
