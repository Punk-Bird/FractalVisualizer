using System;
using System.Drawing;
using System.Collections.Generic;
using System.Linq;

namespace FractalVisualizer
{
    public class DragonCurve
    {
        private List<PointF> points;

        public int Depth { get; set; } = 10;
        public Color CurveColor { get; set; } = Color.DarkBlue;
        public float LineThickness { get; set; } = 1.0f;
        public double Angle { get; set; } = 90.0;

        // Новые параметры для множественных изгибов
        public int FoldsPerIteration { get; set; } = 2; // 2 = классический вариант (один изгиб)
        public double FoldAngleVariation { get; set; } = 0.0; // Вариация углов между изгибами

        // Существующие параметры для масштабирования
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

                // Начальные точки
                PointF start = new PointF(width * 0.2f, height * 0.5f);
                PointF end = new PointF(width * 0.8f, height * 0.5f);

                points.Add(start);

                if (FoldsPerIteration == 2)
                {
                    // Классический алгоритм для обратной совместимости
                    GenerateDragonRecursive(start, end, Depth, 1);
                }
                else
                {
                    // Новый алгоритм с множественными изгибами
                    GenerateMultiFoldDragon(start, end, Depth, 1);
                }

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

            return new PointF(
                (point.X - width / 2) * Scale + centerX,
                (point.Y - height / 2) * Scale + centerY
            );
        }

        // Классический рекурсивный метод (для FoldsPerIteration = 2)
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

        // Новый метод для множественных изгибов
        private void GenerateMultiFoldDragon(PointF p1, PointF p2, int depth, int direction)
        {
            if (depth <= 0)
                return;

            // Генерируем промежуточные точки для множественных изгибов
            List<PointF> foldPoints = GenerateFoldPoints(p1, p2, direction);

            // Рекурсивно обрабатываем каждый сегмент
            for (int i = 0; i < foldPoints.Count; i++)
            {
                PointF currentStart = (i == 0) ? p1 : foldPoints[i - 1];
                PointF currentEnd = foldPoints[i];

                // Чередуем направления для драконьего эффекта
                int currentDirection = (i % 2 == 0) ? direction : -direction;

                GenerateMultiFoldDragon(currentStart, currentEnd, depth - 1, currentDirection);

                if (i > 0) // Первую точку уже добавили на предыдущей итерации
                    points.Add(currentStart);

                points.Add(currentEnd);
            }
        }

        // Генерация точек изгиба для множественных сгибов
        private List<PointF> GenerateFoldPoints(PointF p1, PointF p2, int direction)
        {
            List<PointF> result = new List<PointF>();

            float dx = p2.X - p1.X;
            float dy = p2.Y - p1.Y;
            float segmentLength = (float)Math.Sqrt(dx * dx + dy * dy);

            // Угол исходного отрезка
            double baseAngle = Math.Atan2(dy, dx);

            for (int i = 1; i < FoldsPerIteration; i++)
            {
                double t = (double)i / FoldsPerIteration;

                // Базовое положение на отрезке
                PointF basePoint = new PointF(
                    p1.X + dx * (float)t,
                    p1.Y + dy * (float)t
                );

                // Вычисляем угол изгиба с возможной вариацией
                double currentAngle = Angle;
                if (FoldAngleVariation > 0)
                {
                    double variation = (i % 2 == 0 ? 1 : -1) * FoldAngleVariation;
                    currentAngle += variation;
                }

                double angleRad = currentAngle * Math.PI / 180.0;

                // Перпендикулярное смещение
                float offsetX = (float)(direction * Math.Sin(baseAngle) * segmentLength * Math.Tan(angleRad / 2) * 0.3);
                float offsetY = (float)(-direction * Math.Cos(baseAngle) * segmentLength * Math.Tan(angleRad / 2) * 0.3);

                // Чередуем направление для каждого изгиба
                if (i % 2 == 1)
                {
                    offsetX = -offsetX;
                    offsetY = -offsetY;
                }

                PointF foldPoint = new PointF(
                    basePoint.X + offsetX,
                    basePoint.Y + offsetY
                );

                result.Add(foldPoint);
            }

            return result;
        }

        // Альтернативный метод - более геометрический подход
        private List<PointF> GenerateFoldPointsGeometric(PointF p1, PointF p2, int direction)
        {
            List<PointF> result = new List<PointF>();

            // Длина исходного отрезка
            float length = Distance(p1, p2);
            float foldLength = length / FoldsPerIteration;

            // Угол исходного отрезка
            double baseAngle = Math.Atan2(p2.Y - p1.Y, p2.X - p1.X);

            PointF current = p1;

            for (int i = 1; i < FoldsPerIteration; i++)
            {
                // Угол для текущего изгиба
                double foldAngle = baseAngle + direction * (Angle * Math.PI / 180.0) * Math.Pow(-1, i);

                current = new PointF(
                    current.X + (float)(foldLength * Math.Cos(foldAngle)),
                    current.Y + (float)(foldLength * Math.Sin(foldAngle))
                );

                result.Add(current);
                direction = -direction; // Чередуем направление
            }

            return result;
        }

        private float Distance(PointF p1, PointF p2)
        {
            float dx = p2.X - p1.X;
            float dy = p2.Y - p1.Y;
            return (float)Math.Sqrt(dx * dx + dy * dy);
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
            FoldsPerIteration = 2; // Возвращаем к классическому варианту
        }

        public void Pan(float dx, float dy)
        {
            PanOffset = new PointF(PanOffset.X + dx, PanOffset.Y + dy);
        }
    }
}