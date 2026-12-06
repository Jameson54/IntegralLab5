namespace IntegralLab5
{
    public class PlotData
    {
        public ExpressionParser Parser { get; set; }
        public string FunctionText { get; set; }
        public double A { get; set; }
        public double B { get; set; }
        public IntegrationMethod Method { get; set; }
        public int N { get; set; }
        public double Value { get; set; }
        public bool HasValue { get; set; }
    }
}
