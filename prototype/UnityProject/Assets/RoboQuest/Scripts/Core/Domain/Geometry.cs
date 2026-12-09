namespace RoboQuest.Core.Domain
{
    public struct Position3
    {
        public readonly double X;
        public readonly double Y;
        public readonly double Z;

        public Position3(double x, double y, double z)
        {
            X = x;
            Y = y;
            Z = z;
        }

        public bool IsFinite => IsFiniteNumber(X) && IsFiniteNumber(Y) && IsFiniteNumber(Z);

        private static bool IsFiniteNumber(double value)
        {
            return !double.IsNaN(value) && !double.IsInfinity(value);
        }
    }
}
