using System;
using System.Collections.Generic;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Media;

namespace BfoApp
{
    // график сходимости
    public class ConvergenceChart : Control
    {
        private List<double> data = new List<double>();

        public void SetData(List<double> values)
        {
            data = values;
            InvalidateVisual();
        }

        public override void Render(DrawingContext ctx)
        {
            double w = Bounds.Width, h = Bounds.Height;
            if (w <= 0 || h <= 0) return;
            
            ctx.FillRectangle(Brushes.White, new Rect(0, 0, w, h));
            ctx.DrawRectangle(new Pen(Brushes.Gray, 1), new Rect(0, 0, w, h));

            if (data == null || data.Count < 2) return;
            
            double maxVal = 0;
            foreach (var v in data) if (v > maxVal) maxVal = v;
            if (maxVal <= 0) maxVal = 1;
            
            var pen = new Pen(Brushes.Blue, 2);
            double stepX = w / (data.Count - 1);
            Point prev = new Point(0, h - data[0] / maxVal * h);
            for (int i = 1; i < data.Count; i++)
            {
                Point cur = new Point(i * stepX, h - data[i] / maxVal * h);
                ctx.DrawLine(pen, prev, cur);
                prev = cur;
            }
        }
    }
}
