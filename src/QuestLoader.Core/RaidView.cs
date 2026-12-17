namespace QuestLoader.Core
{
    public enum RaidTab { Tasks, Map }

    /// <summary>The in-raid window: whether it is open, and which tab it shows.</summary>
    public sealed class RaidView
    {
        public bool IsOpen { get; private set; }

        /// <summary>Kept when the window closes, so it reopens on the same tab.</summary>
        public RaidTab Tab { get; set; } = RaidTab.Tasks;

        public void PressShortcut() => IsOpen = !IsOpen;

        /// <summary>Returns true if Esc closed the window, so the game must not also react to it.</summary>
        public bool PressEscape()
        {
            if (!IsOpen) return false;
            IsOpen = false;
            return true;
        }
    }
}
