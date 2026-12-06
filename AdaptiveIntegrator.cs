using System;

namespace IntegralLab5
{
    public class AdaptiveIntegrator
    {
        private const int MaxDoublings = 20;
        private const int MaxN = 1048576;
        private const int StartN = 4;

        public CalculationResult FindOptimal(IntegrationMethod method, ExpressionParser parser, double a, double b, double eps)
        {
            CalculationResult result;
            int n;
            int step;
            double previousValue;
            double currentValue;
            double difference;
            bool hasPrevious;
            bool reached;

            result = new CalculationResult();
            result.Method = method;
            result.LimitReached = false;
            result.OptimalN = StartN;
            result.Value = 0.0;

            n = StartN;
            previousValue = 0.0;
            hasPrevious = false;
            reached = false;
            step = 0;

            while (step <= MaxDoublings)
            {
                if (n > MaxN)
                {
                    break;
                }

                currentValue = method.Calculate(parser, a, b, n);
                difference = 0.0;

                if (hasPrevious)
                {
                    difference = Math.Abs(currentValue - previousValue);
                }

                IntegrationAttempt attempt;
                attempt = new IntegrationAttempt();
                attempt.Method = method;
                attempt.N = n;
                attempt.Value = currentValue;
                attempt.Difference = difference;
                attempt.IsOptimal = false;
                result.Attempts.Add(attempt);

                if (hasPrevious && difference <= eps)
                {
                    attempt.IsOptimal = true;
                    result.Value = currentValue;
                    result.OptimalN = n;
                    reached = true;
                    break;
                }

                previousValue = currentValue;
                hasPrevious = true;

                if (n == MaxN)
                {
                    break;
                }

                n = n * 2;
                if (n > MaxN)
                {
                    n = MaxN;
                }

                ++step;
            }

            if (!reached)
            {
                MarkLastAsOptimal(result);
                result.LimitReached = true;
            }

            return result;
        }

        private void MarkLastAsOptimal(CalculationResult result)
        {
            IntegrationAttempt lastAttempt;
            int lastIndex;

            lastIndex = result.Attempts.Count - 1;
            if (lastIndex < 0)
            {
                return;
            }

            lastAttempt = result.Attempts[lastIndex];
            lastAttempt.IsOptimal = true;
            result.Value = lastAttempt.Value;
            result.OptimalN = lastAttempt.N;
        }
    }
}
