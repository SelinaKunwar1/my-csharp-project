namespace Practise;

public class Circle
{
        public const double PI = 3.14;

        public double Radius { get; set; }

        public Circle(double radius)
        {
            Radius = radius;
        }

        public double CalculateArea()
        {
            return PI * Radius * Radius;
        }

        public double CalculatePerimeter()
        {
            return 2 * PI * Radius;
        }
}
