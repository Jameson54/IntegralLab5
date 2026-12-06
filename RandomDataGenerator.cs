using System;
using System.Collections.Generic;

namespace IntegralLab5
{
    public class RandomDataGenerator
    {
        private class Example
        {
            public string FunctionText;
            public double A;
            public double B;

            public Example(string functionText, double a, double b)
            {
                FunctionText = functionText;
                A = a;
                B = b;
            }
        }

        private Random random;
        private List<Example> examples;
        private List<double> epsValues;

        public RandomDataGenerator()
        {
            random = new Random();
            examples = new List<Example>();
            epsValues = new List<double>();

            examples.Add(new Example("x*x", 0.0, 1.0));
            examples.Add(new Example("sin(x)", 0.0, Math.PI));
            examples.Add(new Example("cos(x)", 0.0, Math.PI / 2.0));
            examples.Add(new Example("1/(1+x*x)", 0.0, 1.0));
            examples.Add(new Example("exp(-x*x)", 0.0, 2.0));
            examples.Add(new Example("sqrt(x+2)", -1.0, 2.0));
            examples.Add(new Example("x^3 - 2*x + 1", -1.0, 2.0));
            examples.Add(new Example("abs(x)", -1.0, 1.0));
            examples.Add(new Example("ln(x+2)", -1.0, 1.0));
            examples.Add(new Example("1/x", 1.0, 3.0));

            epsValues.Add(0.1);
            epsValues.Add(0.01);
            epsValues.Add(0.001);
            epsValues.Add(0.0001);
        }

        public void Generate(out string function, out double a, out double b, out double eps)
        {
            int exampleIndex;
            int epsIndex;
            Example example;

            exampleIndex = random.Next(examples.Count);
            epsIndex = random.Next(epsValues.Count);
            example = examples[exampleIndex];

            function = example.FunctionText;
            a = example.A;
            b = example.B;
            eps = epsValues[epsIndex];
        }
    }
}
