using System.Collections.Generic;

namespace IntegralLab5
{
    public class IntegrationAttempt
    {
        public IntegrationMethod Method { get; set; }
        public int N { get; set; }
        public double Value { get; set; }
        public double Difference { get; set; }
        public bool IsOptimal { get; set; }
    }

    public class CalculationResult
    {
        public IntegrationMethod Method { get; set; }
        public double Value { get; set; }
        public int OptimalN { get; set; }
        public bool LimitReached { get; set; }
        public List<IntegrationAttempt> Attempts { get; set; }

        public CalculationResult()
        {
            Attempts = new List<IntegrationAttempt>();
        }
    }
}
