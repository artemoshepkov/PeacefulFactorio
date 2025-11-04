using System;
using UnityEngine;

namespace _Project.Scripts.Whisper_of_tea.Domain.ValueObjects
{
    public readonly struct GridRect : IEquatable<GridRect>
    {
        private readonly Vector2Int _origin;
        private readonly Vector2Int _size;

        public GridRect(Vector2Int origin, Vector2Int size)
        {
            _origin = origin;
            
            if (size.x < 1 || size.y < 1)
                throw new ArgumentException("Grid size must be greater than 1!");
            
            _size = size;
        }

        public int X => _origin.x;
        public int Y => _origin.y;
        public int Width => _size.x;
        public int Height => _size.y;
        
        public int Left => X;
        public int Right => X + Width - 1;
        public int Bottom => Y;
        public int Top => Y + Height - 1;
        
        public bool Overlaps(GridRect other)
        {
            if (Left > other.Right
                || Right < other.Left
                || Top < other.Bottom
                || Bottom > other.Top)
                return false;
            
            return true;
        }

        public bool Equals(GridRect other) => _origin.Equals(other._origin) && _size.Equals(other._size);
        public override bool Equals(object obj) => obj is GridRect other && Equals(other);
        public override int GetHashCode() => HashCode.Combine(_origin, _size);
    }
}