using System;

namespace Lab17_Variant5
{
    public abstract class Triangle
    {
        protected double a;
        protected double b;
        protected double angle; // кут між сторонами у градусах

        public Triangle(double a, double b, double angle)
        {
            if (a <= 0 || b <= 0)
                throw new ArgumentException("Сторони повинні бути більші за 0.");

            if (angle <= 0 || angle >= 180)
                throw new ArgumentException("Кут повинен бути в межах від 0 до 180 градусів.");

            this.a = a;
            this.b = b;
            this.angle = angle;
        }

        public virtual double CalculateArea()
        {
            double radians = angle * Math.PI / 180.0;
            return 0.5 * a * b * Math.Sin(radians);
        }

        public virtual double CalculatePerimeter()
        {
            double radians = angle * Math.PI / 180.0;
            double c = Math.Sqrt(a * a + b * b - 2 * a * b * Math.Cos(radians));
            return a + b + c;
        }

        public virtual string GetInfo()
        {
            return $"a = {a}, b = {b}, кут = {angle}";
        }
    }

    public class RightTriangle : Triangle
    {
        public RightTriangle(double a, double b)
            : base(a, b, 90)
        {
        }

        public override double CalculateArea()
        {
            return 0.5 * a * b;
        }

        public override double CalculatePerimeter()
        {
            double c = Math.Sqrt(a * a + b * b);
            return a + b + c;
        }

        public override string GetInfo()
        {
            return $"Прямокутний трикутник: катет1 = {a}, катет2 = {b}, кут = 90";
        }
    }

    public class IsoscelesTriangle : Triangle
    {
        public IsoscelesTriangle(double side, double baseSide, double angle)
            : base(side, baseSide, angle)
        {
        }

        public override double CalculateArea()
        {
            double radians = angle * Math.PI / 180.0;
            return 0.5 * a * b * Math.Sin(radians);
        }

        public override double CalculatePerimeter()
        {
            return 2 * a + b;
        }

        public override string GetInfo()
        {
            return $"Рівнобедрений трикутник: бічна сторона = {a}, основа = {b}, кут = {angle}";
        }
    }

    public class EquilateralTriangle : Triangle
    {
        public EquilateralTriangle(double side)
            : base(side, side, 60)
        {
        }

        public override double CalculateArea()
        {
            return (Math.Sqrt(3) / 4) * a * a;
        }

        public override double CalculatePerimeter()
        {
            return 3 * a;
        }

        public override string GetInfo()
        {
            return $"Рівносторонній трикутник: сторона = {a}, кут = 60";
        }
    }
}