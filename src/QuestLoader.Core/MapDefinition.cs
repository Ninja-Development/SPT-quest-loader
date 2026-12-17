using System;

namespace QuestLoader.Core
{
    /// <summary>A point on the ground in game world coordinates (the game's X and Z axes).</summary>
    public readonly struct WorldPoint
    {
        public WorldPoint(double x, double z) { X = x; Z = z; }
        public double X { get; }
        public double Z { get; }
    }

    /// <summary>A position on a map picture. (0,0) is the top left, (1,1) the bottom right.</summary>
    public readonly struct ImagePoint
    {
        public ImagePoint(double u, double v) { U = u; V = v; }
        public double U { get; }
        public double V { get; }
        public bool IsOnImage => U >= 0 && U <= 1 && V >= 0 && V <= 1;
    }

    /// <summary>How one map picture lines up with the game world.</summary>
    public sealed class MapDefinition
    {
        private readonly double _cos, _sin, _minX, _maxX, _minY, _maxY;

        public MapDefinition(string imageName, int rotationDegrees, WorldPoint cornerA, WorldPoint cornerB)
        {
            ImageName = imageName;
            var radians = rotationDegrees * Math.PI / 180.0;
            _cos = Math.Cos(radians);
            _sin = Math.Sin(radians);

            var a = Rotate(cornerA);
            var b = Rotate(cornerB);
            _minX = Math.Min(a.x, b.x);
            _maxX = Math.Max(a.x, b.x);
            _minY = Math.Min(a.y, b.y);
            _maxY = Math.Max(a.y, b.y);
        }

        public string ImageName { get; }

        public ImagePoint Project(WorldPoint point)
        {
            var r = Rotate(point);
            return new ImagePoint((r.x - _minX) / (_maxX - _minX), (_maxY - r.y) / (_maxY - _minY));
        }

        private (double x, double y) Rotate(WorldPoint p) =>
            (p.X * _cos - p.Z * _sin, p.X * _sin + p.Z * _cos);
    }
}
