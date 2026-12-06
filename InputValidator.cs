using System;
using System.Globalization;

namespace IntegralLab5
{
    public static class InputValidator
    {
        private const int CheckPointCount = 201;
        private const double MinEpsilon = 0.000000001;

        public static bool TryParseDouble(string text, out double value)
        {
            string normalized;
            bool parsed;

            normalized = string.Empty;
            if (text != null)
            {
                normalized = text.Trim();
            }

            normalized = normalized.Replace(',', '.');
            parsed = double.TryParse(normalized, NumberStyles.Float, CultureInfo.InvariantCulture, out value);
            return parsed;
        }

        public static string ValidateInputs(string functionText, string aText, string bText, string epsText, bool hasMethod, out double a, out double b, out double eps, out ExpressionParser parser)
        {
            string error;
            string checkError;

            a = 0.0;
            b = 0.0;
            eps = 0.0;
            parser = null;

            if (functionText == null || functionText.Trim().Length == 0)
            {
                return "Введите функцию f(x).";
            }

            if (!TryParseDouble(aText, out a))
            {
                return "Нижний предел a задан неверно. Введите число, например 0 или 1,5.";
            }

            if (!TryParseDouble(bText, out b))
            {
                return "Верхний предел b задан неверно. Введите число, например 1 или 3.14.";
            }

            if (a >= b)
            {
                return "Нижний предел a должен быть меньше верхнего предела b.";
            }

            if (!TryParseDouble(epsText, out eps))
            {
                return "Точность ε задана неверно. Введите положительное число, например 0.001.";
            }

            if (eps <= 0.0 || eps < MinEpsilon)
            {
                return "Точность должна быть положительным числом не меньше 1e-9.";
            }

            try
            {
                parser = new ExpressionParser(functionText);
            }
            catch (FormatException ex)
            {
                error = "Ошибка в функции: " + ex.Message;
                return error;
            }

            checkError = CheckFunction(parser, a, b);
            if (checkError.Length > 0)
            {
                return checkError;
            }

            if (!hasMethod)
            {
                return "Выберите хотя бы один метод.";
            }

            return string.Empty;
        }

        public static string CheckFunction(ExpressionParser parser, double a, double b)
        {
            int i;
            double x;
            double y;
            double step;
            string message;

            step = (b - a) / (CheckPointCount - 1);
            i = 0;

            for (i = 0; i < CheckPointCount; ++i)
            {
                x = a + i * step;
                try
                {
                    y = parser.Evaluate(x);
                }
                catch (Exception)
                {
                    message = "Функция не определена в точке x = " + x.ToString("G6", CultureInfo.InvariantCulture) + ".";
                    return message;
                }

                if (double.IsNaN(y) || double.IsInfinity(y))
                {
                    message = "Функция не определена в точке x = " + x.ToString("G6", CultureInfo.InvariantCulture) + ".";
                    return message;
                }
            }

            return string.Empty;
        }
    }
}
