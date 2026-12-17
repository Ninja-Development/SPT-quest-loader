namespace QuestLoader.Core
{
    /// <summary>What the bottom block of the loading screen shows: a map, or a line of text.</summary>
    public sealed class BottomBlock
    {
        public const string NoMapText = "No map found";

        private BottomBlock(MapDefinition? map, string? message)
        {
            Map = map;
            Message = message;
        }

        public MapDefinition? Map { get; }
        public string? Message { get; }

        public static BottomBlock For(string locationId)
        {
            var map = MapCatalog.Find(locationId);
            return map != null ? new BottomBlock(map, null) : new BottomBlock(null, NoMapText);
        }
    }
}
