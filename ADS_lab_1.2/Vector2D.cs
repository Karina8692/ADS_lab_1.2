using System;

namespace ADS_Lab_1_2
{
    class Vector2D
    {
        public double X { get; private set; }
        public double Y { get; private set; }

        public Vector2D(double x, double y)
        {
            X = x;
            Y = y;
        }

        public double GetPolarRadius()
        {
            return Math.Sqrt(X * X + Y * Y);
        }

        public double GetAngleWithOY()
        {
            double r = GetPolarRadius();
            if (r == 0) return 0;

            double angleRadians = Math.Acos(Y / r);
            return angleRadians * 180.0 / Math.PI;
        }

        public int GetKey()
        {
            return (int)Math.Round(GetAngleWithOY());
        }

        public override string ToString()
        {
            return string.Format("Вектор X: {0,6:F2}, Y: {1,6:F2} | r: {2,5:F2} | Кут OY: {3,6:F2}°",
                X, Y, GetPolarRadius(), GetAngleWithOY());
        }
    }
}