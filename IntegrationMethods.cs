using System;

namespace IntegralLab5
{
    public enum MethodKind
    {
        Rectangle,
        Trapezoid,
        Simpson
    }

    public abstract class IntegrationMethod
    {
        public abstract string Name { get; }

        public abstract MethodKind Kind { get; }

        public abstract double Calculate(ExpressionParser parser, double a, double b, int n);
    }

    public class RectangleMethod : IntegrationMethod
    {
        public override string Name
        {
            get
            {
                return "Метод прямоугольников";
            }
        }

        public override MethodKind Kind
        {
            get
            {
                return MethodKind.Rectangle;
            }
        }

        public override double Calculate(ExpressionParser parser, double a, double b, int n)
        {
            double h;
            double sum;
            double x;
            double result;
            int i;

            h = (b - a) / n;
            sum = 0.0;
            i = 0;

            for (i = 0; i < n; ++i)
            {
                x = a + i * h;
                sum = sum + parser.Evaluate(x);
            }

            result = h * sum;
            return result;
        }
    }

    public class TrapezoidMethod : IntegrationMethod
    {
        public override string Name
        {
            get
            {
                return "Метод трапеций";
            }
        }

        public override MethodKind Kind
        {
            get
            {
                return MethodKind.Trapezoid;
            }
        }

        public override double Calculate(ExpressionParser parser, double a, double b, int n)
        {
            double h;
            double sum;
            double x;
            double result;
            int i;

            h = (b - a) / n;
            sum = (parser.Evaluate(a) + parser.Evaluate(b)) / 2.0;
            i = 1;

            for (i = 1; i < n; ++i)
            {
                x = a + i * h;
                sum = sum + parser.Evaluate(x);
            }

            result = h * sum;
            return result;
        }
    }

    public class SimpsonMethod : IntegrationMethod
    {
        public override string Name
        {
            get
            {
                return "Метод парабол (Симпсона)";
            }
        }

        public override MethodKind Kind
        {
            get
            {
                return MethodKind.Simpson;
            }
        }

        public override double Calculate(ExpressionParser parser, double a, double b, int n)
        {
            int correctedN;
            double h;
            double sum;
            double x;
            double result;
            int i;
            int remainder;

            correctedN = n;
            if (correctedN < 2)
            {
                correctedN = 2;
            }

            remainder = correctedN % 2;
            if (remainder != 0)
            {
                ++correctedN;
            }

            h = (b - a) / correctedN;
            sum = parser.Evaluate(a) + parser.Evaluate(b);
            i = 1;

            // Для Симпсона нечётные индексы идут с коэффициентом 4, чётные — с коэффициентом 2.
            for (i = 1; i < correctedN; ++i)
            {
                x = a + i * h;
                if (i % 2 == 0)
                {
                    sum = sum + 2.0 * parser.Evaluate(x);
                }
                else
                {
                    sum = sum + 4.0 * parser.Evaluate(x);
                }
            }

            result = (h / 3.0) * sum;
            return result;
        }
    }
}
