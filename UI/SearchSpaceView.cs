using System;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Media;

namespace BfoApp
{
    public class SearchSpaceView : Control
    {
        private IterationSnapshot snapshot;
        private double min = -5.12, max = 5.12;
        
        public void Update(IterationSnapshot snap, double min, double max)
        {
            this.snapshot = snap;
            this.min = min;
            this.max = max;
            InvalidateVisual();
        }
        
        private Point ToScreen(double fx, double fy, double w, double h)
        {
            double px = (fx - min) / (max - min) * w;
            double py = (1 - (fy - min) / (max - min)) * h;
            return new Point(px, py);
        }

        public override void Render(DrawingContext ctx)
        {
            double w = Bounds.Width, h = Bounds.Height;
            if (w <= 0 || h <= 0) return;
            
            int cells = 60;
            double maxVal = 80.0;
            for (int i = 0; i < cells; i++)
                for (int j = 0; j < cells; j++)
                {
                    double fx = min + (max - min) * i / cells;
                    double fy = min + (max - min) * j / cells;
                    double v = 10 * 2
                        + (fx * fx - 10 * Math.Cos(2 * Math.PI * fx))
                        + (fy * fy - 10 * Math.Cos(2 * Math.PI * fy));
                    byte shade = (byte)(40 + 200 * Math.Min(1.0, v / maxVal));
                    var color = Color.FromRgb((byte)(shade / 3), (byte)(shade / 2), shade);
                    var rect = new Rect(i * w / cells, (cells - 1 - j) * h / cells,
                                        w / cells + 1, h / cells + 1);
                    ctx.FillRectangle(new SolidColorBrush(color), rect);
                }

            if (snapshot == null) return;
            
            var bact = new SolidColorBrush(Colors.Yellow);
            foreach (var p in snapshot.Positions)
            {
                var pt = ToScreen(p[0], p[1], w, h);
                ctx.DrawEllipse(bact, null, pt, 3, 3);
            }
            
            var bestPen = new Pen(Brushes.Red, 2);
            var bp = ToScreen(snapshot.BestPosition[0], snapshot.BestPosition[1], w, h);
            ctx.DrawEllipse(new SolidColorBrush(Colors.Red), bestPen, bp, 6, 6);
        }
    }
}
