using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.Windows.Forms;

namespace IntegralLab5
{
    public partial class Form1 : Form
    {
        private AdaptiveIntegrator integrator;
        private RandomDataGenerator generator;
        private PlotRenderer plotRenderer;
        private List<CalculationResult> results;
        private ExpressionParser currentParser;
        private string currentFunctionText;
        private double left;
        private double right;
        private double epsilon;
        private IntegrationMethod selectedMethod;
        private int selectedN;
        private double selectedValue;
        private bool hasSelectedValue;

        public Form1()
        {
            integrator = new AdaptiveIntegrator();
            generator = new RandomDataGenerator();
            plotRenderer = new PlotRenderer();
            results = new List<CalculationResult>();
            currentParser = null;
            currentFunctionText = "x*x";
            left = 0.0;
            right = 1.0;
            epsilon = 0.001;
            selectedMethod = null;
            selectedN = 0;
            selectedValue = 0.0;
            hasSelectedValue = false;

            InitializeComponent();
        }

        private void miCalculate_Click(object sender, EventArgs e)
        {
            try
            {
                CalculateIntegral();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Произошла ошибка: " + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void CalculateIntegral()
        {
            string functionText;
            string error;
            double a;
            double b;
            double eps;
            ExpressionParser parser;
            bool hasMethod;
            bool hasLimitReached;
            int i;

            functionText = txtFunction.Text;
            a = 0.0;
            b = 0.0;
            eps = 0.0;
            parser = null;
            hasMethod = chkRectangle.Checked || chkTrapezoid.Checked || chkSimpson.Checked;

            error = InputValidator.ValidateInputs(functionText, txtA.Text, txtB.Text, txtEps.Text, hasMethod, out a, out b, out eps, out parser);
            if (error.Length > 0)
            {
                MessageBox.Show(error, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            currentParser = parser;
            currentFunctionText = functionText.Trim();
            left = a;
            right = b;
            epsilon = eps;

            results.Clear();
            gridResults.Rows.Clear();
            selectedMethod = null;
            selectedN = 0;
            selectedValue = 0.0;
            hasSelectedValue = false;

            hasLimitReached = false;

            if (chkRectangle.Checked)
            {
                RectangleMethod rectangleMethod;
                CalculationResult rectangleResult;
                rectangleMethod = new RectangleMethod();
                rectangleResult = integrator.FindOptimal(rectangleMethod, currentParser, left, right, epsilon);
                results.Add(rectangleResult);
                AddResultToGrid(rectangleResult);
                if (rectangleResult.LimitReached)
                {
                    hasLimitReached = true;
                }
            }

            if (chkTrapezoid.Checked)
            {
                TrapezoidMethod trapezoidMethod;
                CalculationResult trapezoidResult;
                trapezoidMethod = new TrapezoidMethod();
                trapezoidResult = integrator.FindOptimal(trapezoidMethod, currentParser, left, right, epsilon);
                results.Add(trapezoidResult);
                AddResultToGrid(trapezoidResult);
                if (trapezoidResult.LimitReached)
                {
                    hasLimitReached = true;
                }
            }

            if (chkSimpson.Checked)
            {
                SimpsonMethod simpsonMethod;
                CalculationResult simpsonResult;
                simpsonMethod = new SimpsonMethod();
                simpsonResult = integrator.FindOptimal(simpsonMethod, currentParser, left, right, epsilon);
                results.Add(simpsonResult);
                AddResultToGrid(simpsonResult);
                if (simpsonResult.LimitReached)
                {
                    hasLimitReached = true;
                }
            }

            SelectOptimalRow();

            if (!hasSelectedValue)
            {
                for (i = 0; i < gridResults.Rows.Count; ++i)
                {
                    DataGridViewRow row;
                    IntegrationAttempt attempt;

                    row = gridResults.Rows[i];
                    attempt = row.Tag as IntegrationAttempt;
                    if (attempt != null)
                    {
                        row.Selected = true;
                        break;
                    }
                }
            }

            panelGraph.Invalidate();

            if (hasLimitReached)
            {
                MessageBox.Show("Точность не достигнута для одного или нескольких методов, показано максимальное число разбиений.", "Предупреждение", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void AddResultToGrid(CalculationResult result)
        {
            int i;
            int count;

            count = result.Attempts.Count;
            i = 0;
            for (i = 0; i < count; ++i)
            {
                IntegrationAttempt attempt;
                int rowIndex;
                DataGridViewRow row;
                string diffText;
                string optimalText;

                attempt = result.Attempts[i];
                rowIndex = gridResults.Rows.Add();
                row = gridResults.Rows[rowIndex];

                diffText = "—";
                if (i > 0)
                {
                    diffText = attempt.Difference.ToString("E2", CultureInfo.InvariantCulture);
                }

                optimalText = string.Empty;
                if (attempt.IsOptimal)
                {
                    optimalText = "да";
                }

                row.Cells[0].Value = attempt.Method.Name;
                row.Cells[1].Value = attempt.N.ToString(CultureInfo.InvariantCulture);
                row.Cells[2].Value = attempt.Value.ToString("F6", CultureInfo.InvariantCulture);
                row.Cells[3].Value = diffText;
                row.Cells[4].Value = optimalText;
                row.Tag = attempt;
            }
        }

        private void SelectOptimalRow()
        {
            int i;
            int count;

            count = gridResults.Rows.Count;
            i = 0;

            for (i = 0; i < count; ++i)
            {
                DataGridViewRow row;
                IntegrationAttempt attempt;

                row = gridResults.Rows[i];
                attempt = row.Tag as IntegrationAttempt;
                if (attempt != null)
                {
                    if (attempt.IsOptimal)
                    {
                        row.Selected = true;
                        gridResults.CurrentCell = row.Cells[0];
                        ApplyAttemptToPlot(attempt);
                        return;
                    }
                }
            }
        }

        private void gridResults_SelectionChanged(object sender, EventArgs e)
        {
            try
            {
                UpdateSelectionFromGrid();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка при выборе строки: " + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void UpdateSelectionFromGrid()
        {
            DataGridViewRow row;
            IntegrationAttempt attempt;

            if (gridResults.SelectedRows.Count == 0)
            {
                return;
            }

            row = gridResults.SelectedRows[0];
            attempt = row.Tag as IntegrationAttempt;
            if (attempt == null)
            {
                return;
            }

            ApplyAttemptToPlot(attempt);
            panelGraph.Invalidate();
        }

        private void ApplyAttemptToPlot(IntegrationAttempt attempt)
        {
            selectedMethod = attempt.Method;
            selectedN = attempt.N;
            selectedValue = attempt.Value;
            hasSelectedValue = true;
        }

        private void panelGraph_Paint(object sender, PaintEventArgs e)
        {
            try
            {
                DrawPlot(e.Graphics);
            }
            catch (Exception ex)
            {
                DrawErrorOnPanel(e.Graphics, ex.Message);
            }
        }

        private void DrawPlot(Graphics graphics)
        {
            PlotData data;
            data = new PlotData();
            data.Parser = currentParser;
            data.FunctionText = currentFunctionText;
            data.A = left;
            data.B = right;
            data.Method = selectedMethod;
            data.N = selectedN;
            data.Value = selectedValue;
            data.HasValue = hasSelectedValue;

            plotRenderer.Draw(graphics, panelGraph.ClientRectangle, data);
        }

        private void DrawErrorOnPanel(Graphics graphics, string message)
        {
            Brush brush;
            Font font;

            brush = new SolidBrush(Color.DarkRed);
            font = new Font("Segoe UI", 10.0f);

            graphics.Clear(Color.White);
            graphics.DrawString("Ошибка построения графика: " + message, font, brush, 10.0f, 10.0f);

            font.Dispose();
            brush.Dispose();
        }

        private void panelGraph_Resize(object sender, EventArgs e)
        {
            panelGraph.Invalidate();
        }

        private void miRandom_Click(object sender, EventArgs e)
        {
            try
            {
                GenerateRandomData();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка генерации данных: " + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void GenerateRandomData()
        {
            string function;
            double a;
            double b;
            double eps;

            function = string.Empty;
            a = 0.0;
            b = 1.0;
            eps = 0.001;

            generator.Generate(out function, out a, out b, out eps);

            txtFunction.Text = function;
            txtA.Text = a.ToString("0.######", CultureInfo.InvariantCulture);
            txtB.Text = b.ToString("0.######", CultureInfo.InvariantCulture);
            txtEps.Text = eps.ToString("0.########", CultureInfo.InvariantCulture);

            ClearResultsOnly();
            PrepareFunctionForPreview();
            panelGraph.Invalidate();
        }

        private void PrepareFunctionForPreview()
        {
            string error;
            double a;
            double b;
            double eps;
            ExpressionParser parser;
            bool hasMethod;

            a = 0.0;
            b = 0.0;
            eps = 0.0;
            parser = null;
            hasMethod = true;

            error = InputValidator.ValidateInputs(txtFunction.Text, txtA.Text, txtB.Text, txtEps.Text, hasMethod, out a, out b, out eps, out parser);
            if (error.Length > 0)
            {
                currentParser = null;
                return;
            }

            currentParser = parser;
            currentFunctionText = txtFunction.Text.Trim();
            left = a;
            right = b;
            epsilon = eps;
        }

        private void miClear_Click(object sender, EventArgs e)
        {
            try
            {
                ClearAll();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка при очистке: " + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ClearAll()
        {
            txtFunction.Text = "x*x";
            txtA.Text = "0";
            txtB.Text = "1";
            txtEps.Text = "0.001";

            currentFunctionText = "x*x";
            left = 0.0;
            right = 1.0;
            epsilon = 0.001;
            currentParser = null;

            ClearResultsOnly();
            panelGraph.Invalidate();
        }

        private void ClearResultsOnly()
        {
            results.Clear();
            gridResults.Rows.Clear();
            selectedMethod = null;
            selectedN = 0;
            selectedValue = 0.0;
            hasSelectedValue = false;
        }

        private void miExit_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void miAbout_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Лабораторная работа №5\nВычисление определённого интеграла\n\nПрограмма строит график функции, вычисляет интеграл методами прямоугольников, трапеций и Симпсона, подбирает оптимальное число разбиений и показывает историю подбора.", "О программе", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}
