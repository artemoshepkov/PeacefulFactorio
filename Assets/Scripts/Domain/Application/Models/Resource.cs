using System;

namespace _Project.Scripts.Whisper_of_tea.Domain.ValueObjects
{
    public readonly struct Resource : IEquatable<Resource>
    {
        public int Amount { get; }
        
        public Resource(int amount)
        {
            if (amount < 0)
                throw new ArgumentOutOfRangeException(nameof(amount) + ": currency amount cannot be negative!");
            
            Amount = Math.Max(0, amount);
        }

        public static Resource operator +(Resource a, Resource b) => new(a.Amount + b.Amount);

        public static Resource operator -(Resource a, Resource b) 
            => new(Math.Max(0, a.Amount - b.Amount));
    
        public bool Equals(Resource other) => Amount == other.Amount;
    }
}