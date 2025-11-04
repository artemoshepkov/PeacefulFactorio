using System;
using _Project.Scripts.Whisper_of_tea.Domain.ValueObjects;

namespace _Project.Scripts.Whisper_of_tea.Domain.Entities
{
    public class Building
    {
        public BuildingType Type;
        public GridRect Rect;
        
        public override int GetHashCode() => HashCode.Combine(Type, Rect);

        public override bool Equals(object obj)
        {
            if (obj is not Building other) return false;
            return Type == other.Type && Rect.Equals(other.Rect);
        }
    }
}