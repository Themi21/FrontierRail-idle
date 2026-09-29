using System;

namespace FrontierRail.Domain
{
    /// <summary>
    /// Narrow boundary around economy values so the backing representation can change later
    /// without leaking a number implementation through gameplay code.
    /// </summary>
    public readonly struct GameNumber : IComparable<GameNumber>, IEquatable<GameNumber>
    {
        private readonly double _value;

        private GameNumber(double value)
        {
            _value = value;
        }

        public double Value => _value;

        public static GameNumber Zero => new GameNumber(0d);

        public static GameNumber FromNonNegative(double value)
        {
            if (double.IsNaN(value) || double.IsInfinity(value) || value < 0d)
            {
                throw new ArgumentOutOfRangeException(nameof(value), value, "Economy values must be finite and non-negative.");
            }

            return new GameNumber(value);
        }

        public GameNumber Add(double amount)
        {
            if (double.IsNaN(amount) || double.IsInfinity(amount) || amount < 0d)
            {
                throw new ArgumentOutOfRangeException(nameof(amount), amount, "Amount must be finite and non-negative.");
            }

            return FromNonNegative(_value + amount);
        }

        public GameNumber Add(GameNumber amount)
        {
            return Add(amount._value);
        }

        public bool CanAfford(GameNumber cost)
        {
            return _value + 0.000000001d >= cost._value;
        }

        public GameNumber Spend(GameNumber cost)
        {
            if (!CanAfford(cost))
            {
                throw new InvalidOperationException("Cannot spend more than the current balance.");
            }

            return FromNonNegative(Math.Max(0d, _value - cost._value));
        }

        public int CompareTo(GameNumber other)
        {
            return _value.CompareTo(other._value);
        }

        public bool Equals(GameNumber other)
        {
            return _value.Equals(other._value);
        }

        public override bool Equals(object obj)
        {
            return obj is GameNumber other && Equals(other);
        }

        public override int GetHashCode()
        {
            return _value.GetHashCode();
        }

        public override string ToString()
        {
            return _value.ToString("0.##");
        }
    }
}
