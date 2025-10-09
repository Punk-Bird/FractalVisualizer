using System;
using System.Drawing;
using System.Collections.Generic;

namespace FractalVisualizer
{
    public class DragonCurve
    {
        private List<PointF> points;

        public int Depth { get; set; } = 10;
        public Color CurveColor { get; set; } = Color.DarkBlue;
        public float LineThickness { get; set; } = 1.0f;
        public double Angle { get; set; } = 90.0;

        // Новые параметры для масштабирования
        public float Scale { get; set; } = 1.0f;
        public PointF PanOffset { get; set; } = new PointF(0, 0);

        public DragonCurve()
        {
            points = new List<PointF>();
        }

        public Bitmap GenerateDragonCurve(int width, int height)
        {
            Bitmap bitmap = new Bitmap(width, height);
            using (Graphics g = Graphics.FromImage(bitmap))
            {
                g.Clear(Color.White);
                g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;

                points.Clear();

                // Начальные точки с учетом масштаба
                PointF start = new PointF(width * 0.3f, height * 0.5f);
                PointF end = new PointF(width * 0.7f, height * 0.5f);

                points.Add(start);
                GenerateDragonRecursive(start, end, Depth, 1);
                points.Add(end);

                using (Pen pen = new Pen(CurveColor, LineThickness))
                {
                    for (int i = 0; i < points.Count - 1; i++)
                    {
                        PointF p1 = TransformPoint(points[i], width, height);
                        PointF p2 = TransformPoint(points[i + 1], width, height);
                        g.DrawLine(pen, p1, p2);
                    }
                }
            }
            return bitmap;
        }

        // Преобразование координат с учетом масштаба и смещения
        private PointF TransformPoint(PointF point, int width, int height)
        {
            float centerX = width / 2 + PanOffset.X;
            float centerY = height / 2 + PanOffset.Y;

            // Масштабируем относительно центра
            return new PointF(
                (point.X - width / 2) * Scale + centerX,
                (point.Y - height / 2) * Scale + centerY
            );
        }

        private void GenerateDragonRecursive(PointF p1, PointF p2, int depth, int direction)
        {
            if (depth <= 0)
                return;

            double angleRad = Angle * Math.PI / 180.0;

            PointF mid = new PointF(
                (float)((p1.X + p2.X) / 2 + direction * (p2.Y - p1.Y) * Math.Tan(angleRad / 2) / 2),
                (float)((p1.Y + p2.Y) / 2 - direction * (p2.X - p1.X) * Math.Tan(angleRad / 2) / 2)
            );

            GenerateDragonRecursive(p1, mid, depth - 1, 1);
            points.Add(mid);
            GenerateDragonRecursive(mid, p2, depth - 1, -1);
        }

        // Методы для управления масштабом и смещением
        public void ZoomIn()
        {
            Scale *= 1.2f;
        }

        public void ZoomOut()
        {
            Scale /= 1.2f;
            if (Scale < 0.1f) Scale = 0.1f;
        }

        public void ResetView()
        {
            Scale = 1.0f;
            PanOffset = new PointF(0, 0);
        }

        public void Pan(float dx, float dy)
        {
            PanOffset = new PointF(PanOffset.X + dx, PanOffset.Y + dy);
        }
    }
}