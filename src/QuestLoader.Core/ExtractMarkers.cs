using System;
using System.Collections.Generic;
using System.Linq;

namespace QuestLoader.Core
{
    /// <summary>An extraction point the player can use in this raid.</summary>
    public sealed class Extract
    {
        public Extract(string name, WorldPoint position)
        {
            Name = name;
            Position = position;
        }

        public string Name { get; }
        public WorldPoint Position { get; }
    }

    /// <summary>Where to draw one extract on the map picture.</summary>
    public sealed class ExtractMarker
    {
        public ExtractMarker(string name, ImagePoint position)
        {
            Name = name;
            Position = position;
        }

        public string Name { get; }
        public ImagePoint Position { get; }
    }

    /// <summary>Used by both the loading screen and the in-raid map tab.</summary>
    public static class ExtractMarkers
    {
        /// <summary>A point outside the picture is moved to its edge, so no extract is silently lost.</summary>
        public static IReadOnlyList<ExtractMarker> For(MapDefinition map, IEnumerable<Extract> extracts) =>
            extracts
                .Select(e =>
                {
                    var p = map.Project(e.Position);
                    return new ExtractMarker(e.Name, new ImagePoint(Clamp(p.U), Clamp(p.V)));
                })
                .ToList();

        private static double Clamp(double value) => Math.Max(0, Math.Min(1, value));
    }
}
