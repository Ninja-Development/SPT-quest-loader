using System;
using System.Collections.Generic;

namespace QuestLoader.Core
{
    /// <summary>
    /// The maps we have a picture for. Rotation and corners come from tarkov.dev's maps.json (MIT).
    /// The keys are the game's location ids. They are not yet checked against the game.
    /// </summary>
    public static class MapCatalog
    {
        private static readonly Dictionary<string, MapDefinition> Maps = Build();

        public static IEnumerable<string> LocationIds => Maps.Keys;

        /// <summary>Returns null when there is no picture for this location.</summary>
        public static MapDefinition? Find(string locationId) =>
            Maps.TryGetValue(locationId, out var map) ? map : null;

        private static Dictionary<string, MapDefinition> Build()
        {
            var maps = new Dictionary<string, MapDefinition>(StringComparer.OrdinalIgnoreCase);

            void Add(MapDefinition map, params string[] ids)
            {
                foreach (var id in ids) maps.Add(id, map);
            }

            MapDefinition Map(string name, int rotation, double ax, double az, double bx, double bz) =>
                new MapDefinition(name, rotation, new WorldPoint(ax, az), new WorldPoint(bx, bz));

            Add(Map("Customs", 180, 698, -307, -372, 237), "bigmap");
            Add(Map("Factory", 90, 77, -64.5, -65.5, 67.4), "factory4_day", "factory4_night");
            Add(Map("GroundZero", 180, 249, -124, -99, 364), "Sandbox", "Sandbox_high");
            Add(Map("Interchange", 180, 598, -442, -433, 426), "Interchange");
            Add(Map("Lighthouse", 180, 515, -998, -545, 725), "Lighthouse");
            // Reserve's picture has its own corners (svgBounds), which differ from the map's.
            Add(Map("Reserve", 180, 289, -274, -303, 272), "RezervBase");
            Add(Map("Shoreline", 180, 504, -415, -1056, 618), "Shoreline");
            Add(Map("StreetsOfTarkov", 180, 323, -295, -280, 532), "TarkovStreets");
            Add(Map("Terminal", 180, 463, -580, -433, 475), "Terminal");
            Add(Map("Woods", 180, 646, -914, -761, 442), "Woods");
            return maps;
        }
    }
}
