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

        // Новые параметры
        public double Angle { get; set; } = 90.0; // Угол поворота в градусах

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
                PointF start = new PointF(width * 0.3f, height * 0.5f);
                PointF end = new PointF(width * 0.7f, height * 0.5f);

                points.Add(start);
                GenerateDragonRecursive(start, end, Depth, 1);
                points.Add(end);

                using (Pen pen = new Pen(CurveColor, LineThickness))
                {
                    for (int i = 0; i < points.Count - 1; i++)
                    {
                        g.DrawLine(pen, points[i], points[i + 1]);
                    }
                }
            }
            return bitmap;
        }

        // Классический алгоритм кривой Дракона
        private void GenerateDragonRecursive(PointF p1, PointF p2, int depth, int direction)
        {
            if (depth <= 0)
                return;

            // Преобразуем угол в радианы
            double angleRad = Angle * Math.PI / 180.0;

            // Классическая формула кривой Дракона с настраиваемым углом
            // Все сегменты остаются равной длины
            PointF mid = new PointF(
                (float)((p1.X + p2.X) / 2 + direction * (p2.Y - p1.Y) * Math.Tan(angleRad / 2) / 2),
                (float)((p1.Y + p2.Y) / 2 - direction * (p2.X - p1.X) * Math.Tan(angleRad / 2) / 2)
            );

            GenerateDragonRecursive(p1, mid, depth - 1, 1);
            points.Add(mid);
            GenerateDragonRecursive(mid, p2, depth - 1, -1);
        }
    }
}