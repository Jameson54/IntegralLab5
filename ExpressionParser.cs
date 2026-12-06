using System;
using System.Collections.Generic;
using System.Globalization;

namespace IntegralLab5
{
    public class ExpressionParser
    {
        private interface INode
        {
            double Evaluate(double x);
        }

        private class NumberNode : INode
        {
            private double value;

            public NumberNode(double value)
            {
                this.value = value;
            }

            public double Evaluate(double x)
            {
                return value;
            }
        }

        private class VariableNode : INode
        {
            public double Evaluate(double x)
            {
                return x;
            }
        }

        private class UnaryNode : INode
        {
            private char operation;
            private INode inner;

            public UnaryNode(char operation, INode inner)
            {
                this.operation = operation;
                this.inner = inner;
            }

            public double Evaluate(double x)
            {
                double value;
                value = inner.Evaluate(x);

                if (operation == '-')
                {
                    return -value;
                }

                return value;
            }
        }

        private class BinaryNode : INode
        {
            private char operation;
            private INode leftNode;
            private INode rightNode;

            public BinaryNode(char operation, INode leftNode, INode rightNode)
            {
                this.operation = operation;
                this.leftNode = leftNode;
                this.rightNode = rightNode;
            }

            public double Evaluate(double x)
            {
                double leftValue;
                double rightValue;

                leftValue = leftNode.Evaluate(x);
                rightValue = rightNode.Evaluate(x);

                if (operation == '+')
                {
                    return leftValue + rightValue;
                }

                if (operation == '-')
                {
                    return leftValue - rightValue;
                }

                if (operation == '*')
                {
                    return leftValue * rightValue;
                }

                if (operation == '/')
                {
                    return leftValue / rightValue;
                }

                if (operation == '^')
                {
                    return Math.Pow(leftValue, rightValue);
                }

                return double.NaN;
            }
        }

        private class FunctionNode : INode
        {
            private string name;
            private INode argument;

            public FunctionNode(string name, INode argument)
            {
                this.name = name;
                this.argument = argument;
            }

            public double Evaluate(double x)
            {
                double value;
                value = argument.Evaluate(x);

                if (name == "sin")
                {
                    return Math.Sin(value);
                }

                if (name == "cos")
                {
                    return Math.Cos(value);
                }

                if (name == "tan")
                {
                    return Math.Tan(value);
                }

                if (name == "asin")
                {
                    return Math.Asin(value);
                }

                if (name == "acos")
                {
                    return Math.Acos(value);
                }

                if (name == "atan")
                {
                    return Math.Atan(value);
                }

                if (name == "exp")
                {
                    return Math.Exp(value);
                }

                if (name == "ln")
                {
                    return Math.Log(value);
                }

                if (name == "lg" || name == "log" || name == "log10")
                {
                    return Math.Log10(value);
                }

                if (name == "sqrt")
                {
                    return Math.Sqrt(value);
                }

                if (name == "abs")
                {
                    return Math.Abs(value);
                }

                return double.NaN;
            }
        }

        private INode root;
        private List<string> tokens;
        private int index;

        public ExpressionParser(string expression)
        {
            string prepared;
            prepared = string.Empty;

            if (expression != null)
            {
                prepared = expression.Trim();
            }

            if (prepared.Length == 0)
            {
                throw new FormatException("Пустое выражение.");
            }

            tokens = Tokenize(prepared);
            index = 0;
            root = ParseExpression();

            if (index < tokens.Count)
            {
                throw new FormatException("Лишний символ в выражении: " + tokens[index] + ".");
            }
        }

        public double Evaluate(double x)
        {
            double result;
            result = root.Evaluate(x);
            return result;
        }

        private List<string> Tokenize(string text)
        {
            List<string> result;
            int i;
            char current;
            string number;
            string name;
            string twoChars;

            result = new List<string>();
            i = 0;

            while (i < text.Length)
            {
                current = text[i];

                if (char.IsWhiteSpace(current))
                {
                    ++i;
                    continue;
                }

                if (char.IsDigit(current) || current == '.')
                {
                    number = ReadNumber(text, ref i);
                    result.Add(number);
                    continue;
                }

                if (char.IsLetter(current))
                {
                    name = ReadName(text, ref i);
                    result.Add(name);
                    continue;
                }

                if (IsOperator(current) || current == '(' || current == ')')
                {
                    result.Add(current.ToString());
                    ++i;
                    continue;
                }

                if (current == ',')
                {
                    result.Add(".");
                    ++i;
                    continue;
                }

                twoChars = current.ToString();
                throw new FormatException("Недопустимый символ: " + twoChars + ".");
            }

            return result;
        }

        private string ReadNumber(string text, ref int i)
        {
            int start;
            int length;
            int dotCount;
            char current;
            string numberText;
            double value;
            string normalized;

            start = i;
            dotCount = 0;

            while (i < text.Length)
            {
                current = text[i];

                if (char.IsDigit(current))
                {
                    ++i;
                    continue;
                }

                if (current == '.' || current == ',')
                {
                    ++dotCount;
                    if (dotCount > 1)
                    {
                        throw new FormatException("В числе не может быть больше одной десятичной точки.");
                    }

                    ++i;
                    continue;
                }

                break;
            }

            length = i - start;
            numberText = text.Substring(start, length);
            normalized = numberText.Replace(',', '.');

            if (normalized == ".")
            {
                throw new FormatException("Число записано неверно.");
            }

            if (!double.TryParse(normalized, NumberStyles.Float, CultureInfo.InvariantCulture, out value))
            {
                throw new FormatException("Число записано неверно: " + numberText + ".");
            }

            return normalized;
        }

        private string ReadName(string text, ref int i)
        {
            int start;
            int length;
            string name;

            start = i;

            while (i < text.Length)
            {
                if (char.IsLetter(text[i]))
                {
                    ++i;
                    continue;
                }

                break;
            }

            length = i - start;
            name = text.Substring(start, length);
            name = name.ToLowerInvariant();
            return name;
        }

        private bool IsOperator(char current)
        {
            if (current == '+' || current == '-' || current == '*' || current == '/' || current == '^')
            {
                return true;
            }

            return false;
        }

        private INode ParseExpression()
        {
            INode node;
            string operation;

            node = ParseTerm();

            while (index < tokens.Count)
            {
                operation = tokens[index];
                if (operation == "+" || operation == "-")
                {
                    ++index;
                    node = new BinaryNode(operation[0], node, ParseTerm());
                    continue;
                }

                break;
            }

            return node;
        }

        private INode ParseTerm()
        {
            INode node;
            string operation;

            node = ParsePower();

            while (index < tokens.Count)
            {
                operation = tokens[index];
                if (operation == "*" || operation == "/")
                {
                    ++index;
                    node = new BinaryNode(operation[0], node, ParsePower());
                    continue;
                }

                break;
            }

            return node;
        }

        private INode ParsePower()
        {
            INode leftNode;
            INode rightNode;

            leftNode = ParseUnary();

            if (index < tokens.Count && tokens[index] == "^")
            {
                ++index;
                rightNode = ParsePower();
                leftNode = new BinaryNode('^', leftNode, rightNode);
            }

            return leftNode;
        }

        private INode ParseUnary()
        {
            string token;
            INode node;

            if (index >= tokens.Count)
            {
                throw new FormatException("Ожидалось число, x или (.");
            }

            token = tokens[index];

            if (token == "+")
            {
                ++index;
                node = ParseUnary();
                return node;
            }

            if (token == "-")
            {
                ++index;
                node = new UnaryNode('-', ParseUnary());
                return node;
            }

            return ParsePrimary();
        }

        private INode ParsePrimary()
        {
            string token;
            double number;
            INode argument;
            INode node;

            if (index >= tokens.Count)
            {
                throw new FormatException("Ожидалось число, x или (.");
            }

            token = tokens[index];

            if (token == "(")
            {
                ++index;
                node = ParseExpression();
                if (index >= tokens.Count || tokens[index] != ")")
                {
                    throw new FormatException("Не хватает закрывающей скобки.");
                }

                ++index;
                return node;
            }

            if (token == ")")
            {
                throw new FormatException("Лишняя закрывающая скобка.");
            }

            if (IsNumberToken(token))
            {
                if (!double.TryParse(token, NumberStyles.Float, CultureInfo.InvariantCulture, out number))
                {
                    throw new FormatException("Число записано неверно: " + token + ".");
                }

                ++index;
                return new NumberNode(number);
            }

            if (token == "x")
            {
                ++index;
                return new VariableNode();
            }

            if (token == "pi")
            {
                ++index;
                return new NumberNode(Math.PI);
            }

            if (token == "e")
            {
                ++index;
                return new NumberNode(Math.E);
            }

            if (IsFunctionName(token))
            {
                ++index;
                if (index >= tokens.Count || tokens[index] != "(")
                {
                    throw new FormatException("После функции " + token + " ожидается скобка.");
                }

                ++index;
                argument = ParseExpression();
                if (index >= tokens.Count || tokens[index] != ")")
                {
                    throw new FormatException("Не хватает закрывающей скобки после функции " + token + ".");
                }

                ++index;
                return new FunctionNode(token, argument);
            }

            if (IsLetterToken(token))
            {
                throw new FormatException("Неизвестная функция или константа: " + token + ".");
            }

            throw new FormatException("Неожиданный элемент в выражении: " + token + ".");
        }

        private bool IsNumberToken(string token)
        {
            char first;
            if (token.Length == 0)
            {
                return false;
            }

            first = token[0];
            if (char.IsDigit(first) || first == '.')
            {
                return true;
            }

            return false;
        }

        private bool IsLetterToken(string token)
        {
            int i;
            if (token.Length == 0)
            {
                return false;
            }

            i = 0;
            while (i < token.Length)
            {
                if (!char.IsLetter(token[i]))
                {
                    return false;
                }

                ++i;
            }

            return true;
        }

        private bool IsFunctionName(string token)
        {
            if (token == "sin" || token == "cos" || token == "tan" || token == "asin" || token == "acos" || token == "atan")
            {
                return true;
            }

            if (token == "exp" || token == "ln" || token == "lg" || token == "log" || token == "log10" || token == "sqrt" || token == "abs")
            {
                return true;
            }

            return false;
        }
    }
}
