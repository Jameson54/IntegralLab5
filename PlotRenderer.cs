using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Globalization;

namespace IntegralLab5
{
    public class PlotRenderer
    {
        private const int LeftMargin = 60;
        private const int RightMargin = 20;
        private const int TopMargin = 20;
        private const int BottomMargin = 45;
        private const int MinPlotWidth = 80;
        private const int MinPlotHeight = 80;
        private const int CurvePointCount = 800;
        private const int MaxDrawParts = 400;
        private const int SimpsonCurvePoints = 20;
        private const float MinRange = 0.000001f;

        public void Draw(Graphics graphics, Rectangle area, PlotData data)
        {
            Rectangle plotArea;
            float xMin;
            float xMax;
            float yMin;
            float yMax;
            float[] yBounds;

            if (graphics == null)
            {
                return;
            }

            if (area.Width <= 0 || area.Height <= 0)
            {
                return;
            }

            graphics.SmoothingMode = SmoothingMode.AntiAlias;
            graphics.Clear(Color.White);

            plotArea = GetPlotArea(area);
            if (plotArea.Width < MinPlotWidth || plotArea.Height < MinPlotHeight)
            {
                DrawMessage(graphics, area, "Окно слишком маленькое для графика.");
                return;
            }

            if (data == null || data.Parser == null)
            {
                DrawAxesAndGrid(graphics, plotArea, -1.0f, 1.0f, -1.0f, 1.0f);
                DrawMessage(graphics, area, "Введите функцию и нажмите «Расчёт → Вычислить».");
                return;
            }

            xMin = (float)data.A;
            xMax = (float)data.B;
            if (xMax <= xMin)
            {
                DrawMessage(graphics, area, "Неверный интервал для графика.");
                return;
            }

            yBounds = GetYBounds(data, xMin, xMax);
            yMin = yBounds[0];
            yMax = yBounds[1];

            DrawAxesAndGrid(graphics, plotArea, xMin, xMax, yMin, yMax);
            DrawPartitions(graphics, plotArea, data, xMin, xMax, yMin, yMax);
            DrawFunctionCurve(graphics, plotArea, data, xMin, xMax, yMin, yMax);
            DrawLegend(graphics, plotArea, data);

            if (!data.HasValue)
            {
                DrawHint(graphics, plotArea, "Нажмите «Расчёт → Вычислить», чтобы увидеть разбиения.");
            }
        }

        private Rectangle GetPlotArea(Rectangle area)
        {
            Rectangle plotArea;
            int width;
            int height;

            width = area.Width - LeftMargin - RightMargin;
            height = area.Height - TopMargin - BottomMargin;
            plotArea = new Rectangle(area.Left + LeftMargin, area.Top + TopMargin, width, height);
            return plotArea;
        }

        private float[] GetYBounds(PlotData data, float xMin, float xMax)
        {
            float[] result;
            double minY;
            double maxY;
            double x;
            double y;
            double step;
            int i;
            double margin;

            result = new float[2];
            minY = 0.0;
            maxY = 0.0;
            step = (xMax - xMin) / (CurvePointCount - 1);
            i = 0;

            for (i = 0; i < CurvePointCount; ++i)
            {
                x = xMin + i * step;
                y = SafeEvaluate(data.Parser, x);
                if (double.IsNaN(y) || double.IsInfinity(y))
                {
                    continue;
                }

                if (y < minY)
                {
                    minY = y;
                }

                if (y > maxY)
                {
                    maxY = y;
                }
            }

            if (minY > 0.0)
            {
                minY = 0.0;
            }

            if (maxY < 0.0)
            {
                maxY = 0.0;
            }

            if (Math.Abs(maxY - minY) < 0.000001)
            {
                minY = minY - 1.0;
                maxY = maxY + 1.0;
            }

            margin = (maxY - minY) * 0.1;
            minY = minY - margin;
            maxY = maxY + margin;

            result[0] = (float)minY;
            result[1] = (float)maxY;
            return result;
        }

        private void DrawAxesAndGrid(Graphics graphics, Rectangle plotArea, float xMin, float xMax, float yMin, float yMax)
        {
            Pen gridPen;
            Pen axisPen;
            Brush textBrush;
            Font font;
            double xStep;
            double yStep;
            double xStart;
            double yStart;
            double value;
            float x;
            float y;
            float axisY;
            float axisX;
            string label;

            gridPen = new Pen(Color.FromArgb(220, 220, 220), 1.0f);
            axisPen = new Pen(Color.Black, 1.0f);
            textBrush = new SolidBrush(Color.Black);
            font = new Font("Segoe UI", 8.0f);

            xStep = GetNiceStep(xMax - xMin);
            yStep = GetNiceStep(yMax - yMin);
            xStart = Math.Floor(xMin / xStep) * xStep;
            yStart = Math.Floor(yMin / yStep) * yStep;

            value = xStart;
            while (value <= xMax + xStep * 0.5)
            {
                if (value >= xMin - xStep * 0.5)
                {
                    x = MapX((float)value, xMin, xMax, plotArea);
                    graphics.DrawLine(gridPen, x, plotArea.Top, x, plotArea.Bottom);
                    label = FormatNumber(value);
                    graphics.DrawString(label, font, textBrush, x - 10.0f, plotArea.Bottom + 4.0f);
                }

                value = value + xStep;
            }

            value = yStart;
            while (value <= yMax + yStep * 0.5)
            {
                if (value >= yMin - yStep * 0.5)
                {
                    y = MapY((float)value, yMin, yMax, plotArea);
                    graphics.DrawLine(gridPen, plotArea.Left, y, plotArea.Right, y);
                    label = FormatNumber(value);
                    graphics.DrawString(label, font, textBrush, 2.0f, y - 7.0f);
                }

                value = value + yStep;
            }

            if (yMin <= 0.0f && yMax >= 0.0f)
            {
                axisY = MapY(0.0f, yMin, yMax, plotArea);
            }
            else
            {
                axisY = MapY(yMin, yMin, yMax, plotArea);
            }

            if (xMin <= 0.0f && xMax >= 0.0f)
            {
                axisX = MapX(0.0f, xMin, xMax, plotArea);
            }
            else
            {
                axisX = MapX(xMin, xMin, xMax, plotArea);
            }

            graphics.DrawLine(axisPen, plotArea.Left, axisY, plotArea.Right, axisY);
            graphics.DrawLine(axisPen, axisX, plotArea.Top, axisX, plotArea.Bottom);
            graphics.DrawString("x", font, textBrush, plotArea.Right - 12.0f, axisY + 2.0f);
            graphics.DrawString("y", font, textBrush, axisX + 4.0f, plotArea.Top + 2.0f);

            font.Dispose();
            textBrush.Dispose();
            axisPen.Dispose();
            gridPen.Dispose();
        }

        private void DrawPartitions(Graphics graphics, Rectangle plotArea, PlotData data, float xMin, float xMax, float yMin, float yMax)
        {
            int n;
            int drawStep;
            double h;
            int i;
            Pen linePen;

            if (!data.HasValue || data.Method == null)
            {
                return;
            }

            n = data.N;
            if (n <= 0)
            {
                return;
            }

            h = (data.B - data.A) / n;
            drawStep = 1;
            if (n > MaxDrawParts)
            {
                drawStep = n / MaxDrawParts;
                if (drawStep < 1)
                {
                    drawStep = 1;
                }
            }

            linePen = new Pen(Color.FromArgb(120, 170, 170, 170), 1.0f);

            i = 0;
            while (i <= n)
            {
                double xValue;
                float xPixel;

                xValue = data.A + i * h;
                xPixel = MapX((float)xValue, xMin, xMax, plotArea);
                graphics.DrawLine(linePen, xPixel, plotArea.Top, xPixel, plotArea.Bottom);
                i = i + drawStep;
            }

            if (data.Method.Kind == MethodKind.Rectangle)
            {
                DrawRectangles(graphics, plotArea, data, xMin, xMax, yMin, yMax, drawStep);
            }
            else if (data.Method.Kind == MethodKind.Trapezoid)
            {
                DrawTrapezoids(graphics, plotArea, data, xMin, xMax, yMin, yMax, drawStep);
            }
            else if (data.Method.Kind == MethodKind.Simpson)
            {
                DrawSimpson(graphics, plotArea, data, xMin, xMax, yMin, yMax, drawStep);
            }

            linePen.Dispose();

            if (n > MaxDrawParts)
            {
                DrawHint(graphics, plotArea, "Показаны не все линии разбиения, n = " + n.ToString(CultureInfo.InvariantCulture) + ".");
            }
        }

        private void DrawRectangles(Graphics graphics, Rectangle plotArea, PlotData data, float xMin, float xMax, float yMin, float yMax, int drawStep)
        {
            int n;
            double h;
            int i;
            Brush fillBrush;
            Pen borderPen;

            n = data.N;
            h = (data.B - data.A) / n;
            fillBrush = new SolidBrush(Color.FromArgb(70, 255, 140, 0));
            borderPen = new Pen(Color.FromArgb(180, 255, 140, 0), 1.0f);
            i = 0;

            while (i < n)
            {
                double xLeft;
                double xRight;
                double yLeft;
                float pxLeft;
                float pxRight;
                float pyZero;
                float pyValue;
                float top;
                float height;

                xLeft = data.A + i * h;
                xRight = xLeft + h;
                yLeft = SafeEvaluate(data.Parser, xLeft);

                if (!double.IsNaN(yLeft) && !double.IsInfinity(yLeft))
                {
                    pxLeft = MapX((float)xLeft, xMin, xMax, plotArea);
                    pxRight = MapX((float)xRight, xMin, xMax, plotArea);
                    pyZero = MapY(0.0f, yMin, yMax, plotArea);
                    pyValue = MapY((float)yLeft, yMin, yMax, plotArea);

                    top = Math.Min(pyZero, pyValue);
                    height = Math.Abs(pyZero - pyValue);

                    if (height < 1.0f)
                    {
                        height = 1.0f;
                    }

                    graphics.FillRectangle(fillBrush, pxLeft, top, pxRight - pxLeft, height);
                    graphics.DrawRectangle(borderPen, pxLeft, top, pxRight - pxLeft, height);
                }

                i = i + drawStep;
            }

            borderPen.Dispose();
            fillBrush.Dispose();
        }

        private void DrawTrapezoids(Graphics graphics, Rectangle plotArea, PlotData data, float xMin, float xMax, float yMin, float yMax, int drawStep)
        {
            int n;
            double h;
            int i;
            Brush fillBrush;
            Pen borderPen;

            n = data.N;
            h = (data.B - data.A) / n;
            fillBrush = new SolidBrush(Color.FromArgb(70, 0, 150, 70));
            borderPen = new Pen(Color.FromArgb(180, 0, 130, 70), 1.0f);
            i = 0;

            while (i < n)
            {
                double xLeft;
                double xRight;
                double yLeft;
                double yRight;
                PointF[] points;

                xLeft = data.A + i * h;
                xRight = xLeft + h;
                yLeft = SafeEvaluate(data.Parser, xLeft);
                yRight = SafeEvaluate(data.Parser, xRight);

                if (!double.IsNaN(yLeft) && !double.IsInfinity(yLeft) && !double.IsNaN(yRight) && !double.IsInfinity(yRight))
                {
                    points = new PointF[4];
                    points[0] = new PointF(MapX((float)xLeft, xMin, xMax, plotArea), MapY(0.0f, yMin, yMax, plotArea));
                    points[1] = new PointF(MapX((float)xLeft, xMin, xMax, plotArea), MapY((float)yLeft, yMin, yMax, plotArea));
                    points[2] = new PointF(MapX((float)xRight, xMin, xMax, plotArea), MapY((float)yRight, yMin, yMax, plotArea));
                    points[3] = new PointF(MapX((float)xRight, xMin, xMax, plotArea), MapY(0.0f, yMin, yMax, plotArea));

                    graphics.FillPolygon(fillBrush, points);
                    graphics.DrawPolygon(borderPen, points);
                }

                i = i + drawStep;
            }

            borderPen.Dispose();
            fillBrush.Dispose();
        }

        private void DrawSimpson(Graphics graphics, Rectangle plotArea, PlotData data, float xMin, float xMax, float yMin, float yMax, int drawStep)
        {
            int n;
            double h;
            int i;
            Brush fillBrush;
            Pen borderPen;
            int pairStep;

            n = data.N;
            h = (data.B - data.A) / n;
            fillBrush = new SolidBrush(Color.FromArgb(70, 120, 0, 160));
            borderPen = new Pen(Color.FromArgb(180, 120, 0, 160), 1.0f);
            pairStep = 2;

            if (drawStep > 2)
            {
                pairStep = drawStep;
                if (pairStep % 2 != 0)
                {
                    ++pairStep;
                }
            }

            i = 0;
            while (i + 1 < n)
            {
                double x0;
                double x1;
                double x2;
                double y0;
                double y1;
                double y2;

                x0 = data.A + i * h;
                x1 = x0 + h;
                x2 = x0 + 2.0 * h;
                y0 = SafeEvaluate(data.Parser, x0);
                y1 = SafeEvaluate(data.Parser, x1);
                y2 = SafeEvaluate(data.Parser, x2);

                if (!IsBadValue(y0) && !IsBadValue(y1) && !IsBadValue(y2))
                {
                    DrawSimpsonPair(graphics, plotArea, xMin, xMax, yMin, yMax, x0, x1, x2, y0, y1, y2, fillBrush, borderPen);
                }

                i = i + pairStep;
            }

            borderPen.Dispose();
            fillBrush.Dispose();
        }

        private void DrawSimpsonPair(Graphics graphics, Rectangle plotArea, float xMin, float xMax, float yMin, float yMax, double x0, double x1, double x2, double y0, double y1, double y2, Brush fillBrush, Pen borderPen)
        {
            PointF[] points;
            int pointCount;
            int i;
            double t;
            double x;
            double y;
            double l0;
            double l1;
            double l2;
            int topIndex;
            int bottomIndex;

            pointCount = SimpsonCurvePoints + 1;
            points = new PointF[pointCount + 2];
            topIndex = 0;
            i = 0;

            for (i = 0; i <= SimpsonCurvePoints; ++i)
            {
                t = (double)i / SimpsonCurvePoints;
                x = x0 + t * (x2 - x0);

                l0 = ((x - x1) * (x - x2)) / ((x0 - x1) * (x0 - x2));
                l1 = ((x - x0) * (x - x2)) / ((x1 - x0) * (x1 - x2));
                l2 = ((x - x0) * (x - x1)) / ((x2 - x0) * (x2 - x1));
                y = y0 * l0 + y1 * l1 + y2 * l2;

                if (IsBadValue(y))
                {
                    y = 0.0;
                }

                points[topIndex] = new PointF(MapX((float)x, xMin, xMax, plotArea), MapY((float)y, yMin, yMax, plotArea));
                ++topIndex;
            }

            points[topIndex] = new PointF(MapX((float)x2, xMin, xMax, plotArea), MapY(0.0f, yMin, yMax, plotArea));
            ++topIndex;
            points[topIndex] = new PointF(MapX((float)x0, xMin, xMax, plotArea), MapY(0.0f, yMin, yMax, plotArea));
            ++topIndex;

            PointF[] polygon;
            polygon = new PointF[topIndex];
            bottomIndex = 0;
            for (bottomIndex = 0; bottomIndex < topIndex; ++bottomIndex)
            {
                polygon[bottomIndex] = points[bottomIndex];
            }

            graphics.FillPolygon(fillBrush, polygon);
            graphics.DrawPolygon(borderPen, polygon);
        }

        private void DrawFunctionCurve(Graphics graphics, Rectangle plotArea, PlotData data, float xMin, float xMax, float yMin, float yMax)
        {
            Pen curvePen;
            GraphicsState state;
            bool hasPrevious;
            PointF previousPoint;
            int i;
            double x;
            double y;
            float px;
            float py;
            PointF currentPoint;

            curvePen = new Pen(Color.DarkBlue, 2.0f);
            state = graphics.Save();
            graphics.SetClip(plotArea);

            hasPrevious = false;
            previousPoint = new PointF(0.0f, 0.0f);
            i = 0;

            for (i = 0; i < CurvePointCount; ++i)
            {
                x = data.A + (data.B - data.A) * i / (CurvePointCount - 1);
                y = SafeEvaluate(data.Parser, x);

                if (IsBadValue(y))
                {
                    hasPrevious = false;
                    continue;
                }

                px = MapX((float)x, xMin, xMax, plotArea);
                py = MapY((float)y, yMin, yMax, plotArea);
                currentPoint = new PointF(px, py);

                if (hasPrevious)
                {
                    if (IsFinitePoint(previousPoint) && IsFinitePoint(currentPoint))
                    {
                        graphics.DrawLine(curvePen, previousPoint, currentPoint);
                    }
                }

                previousPoint = currentPoint;
                hasPrevious = true;
            }

            graphics.Restore(state);
            curvePen.Dispose();
        }

        private void DrawLegend(Graphics graphics, Rectangle plotArea, PlotData data)
        {
            string line1;
            string line2;
            string line3;
            string line4;
            string text;
            Font font;
            Brush textBrush;
            Brush backBrush;
            Pen borderPen;
            SizeF size;
            RectangleF rect;

            line1 = "f(x) = " + data.FunctionText;
            line2 = "Метод: не выбран";
            line3 = "n = -";
            line4 = "I ≈ -";

            if (data.Method != null)
            {
                line2 = "Метод: " + data.Method.Name;
            }

            if (data.HasValue)
            {
                line3 = "n = " + data.N.ToString(CultureInfo.InvariantCulture);
                line4 = "I ≈ " + data.Value.ToString("F6", CultureInfo.InvariantCulture);
            }

            text = line1 + "\n" + line2 + "\n" + line3 + "\n" + line4;
            font = new Font("Segoe UI", 9.0f);
            textBrush = new SolidBrush(Color.Black);
            backBrush = new SolidBrush(Color.FromArgb(220, 255, 255, 255));
            borderPen = new Pen(Color.Gray, 1.0f);

            size = graphics.MeasureString(text, font);
            rect = new RectangleF(plotArea.Left + 8.0f, plotArea.Top + 8.0f, size.Width + 10.0f, size.Height + 10.0f);
            graphics.FillRectangle(backBrush, rect);
            graphics.DrawRectangle(borderPen, rect.X, rect.Y, rect.Width, rect.Height);
            graphics.DrawString(text, font, textBrush, rect.X + 5.0f, rect.Y + 5.0f);

            borderPen.Dispose();
            backBrush.Dispose();
            textBrush.Dispose();
            font.Dispose();
        }

        private void DrawMessage(Graphics graphics, Rectangle area, string message)
        {
            Font font;
            Brush brush;
            SizeF size;
            float x;
            float y;

            font = new Font("Segoe UI", 11.0f);
            brush = new SolidBrush(Color.DimGray);
            size = graphics.MeasureString(message, font);
            x = area.Left + (area.Width - size.Width) / 2.0f;
            y = area.Top + (area.Height - size.Height) / 2.0f;
            graphics.DrawString(message, font, brush, x, y);

            brush.Dispose();
            font.Dispose();
        }

        private void DrawHint(Graphics graphics, Rectangle plotArea, string message)
        {
            Font font;
            Brush brush;

            font = new Font("Segoe UI", 9.0f);
            brush = new SolidBrush(Color.Maroon);
            graphics.DrawString(message, font, brush, plotArea.Left + 10.0f, plotArea.Bottom - 25.0f);
            brush.Dispose();
            font.Dispose();
        }

        private float MapX(float x, float xMin, float xMax, Rectangle plotArea)
        {
            float result;
            float range;

            range = xMax - xMin;
            if (Math.Abs(range) < MinRange)
            {
                range = MinRange;
            }

            result = plotArea.Left + (x - xMin) * plotArea.Width / range;
            return result;
        }

        private float MapY(float y, float yMin, float yMax, Rectangle plotArea)
        {
            float result;
            float range;

            range = yMax - yMin;
            if (Math.Abs(range) < MinRange)
            {
                range = MinRange;
            }

            result = plotArea.Bottom - (y - yMin) * plotArea.Height / range;
            return result;
        }

        private double GetNiceStep(float range)
        {
            double absRange;
            double rough;
            double power;
            double fraction;
            double niceFraction;
            double step;

            absRange = Math.Abs(range);
            if (absRange < 0.000001)
            {
                return 1.0;
            }

            rough = absRange / 8.0;
            power = Math.Pow(10.0, Math.Floor(Math.Log10(rough)));
            fraction = rough / power;
            niceFraction = 1.0;

            if (fraction <= 1.0)
            {
                niceFraction = 1.0;
            }
            else if (fraction <= 2.0)
            {
                niceFraction = 2.0;
            }
            else if (fraction <= 5.0)
            {
                niceFraction = 5.0;
            }
            else
            {
                niceFraction = 10.0;
            }

            step = niceFraction * power;
            if (step <= 0.0)
            {
                step = 1.0;
            }

            return step;
        }

        private string FormatNumber(double value)
        {
            string text;
            double rounded;

            rounded = Math.Round(value, 6);
            text = rounded.ToString("0.######", CultureInfo.InvariantCulture);
            return text;
        }

        private double SafeEvaluate(ExpressionParser parser, double x)
        {
            double y;

            try
            {
                y = parser.Evaluate(x);
            }
            catch (Exception)
            {
                return double.NaN;
            }

            return y;
        }

        private bool IsBadValue(double value)
        {
            if (double.IsNaN(value) || double.IsInfinity(value))
            {
                return true;
            }

            return false;
        }

        private bool IsFinitePoint(PointF point)
        {
            if (float.IsNaN(point.X) || float.IsInfinity(point.X))
            {
                return false;
            }

            if (float.IsNaN(point.Y) || float.IsInfinity(point.Y))
            {
                return false;
            }

            return true;
        }
    }
}
