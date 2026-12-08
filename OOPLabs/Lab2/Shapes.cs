using System;
using System.Drawing;

namespace OOPLabs.Lab2
{
    public abstract class Shape
    {
        protected int x1;
        protected int y1;
        protected int x2;
        protected int y2;

        public void Set(int x1, int y1, int x2, int y2)
        {
            this.x1 = x1;
            this.y1 = y1;
            this.x2 = x2;
            this.y2 = y2;
        }

        public abstract void Show(Graphics graphics);
    }

    public class PointShape : Shape
    {
        public override void Show(Graphics graphics)
        {
            using (Brush brush = new SolidBrush(Color.Black))
            {
                graphics.FillRectangle(brush, x1 - 1, y1 - 1, 3, 3);
            }
        }
    }

    public class LineShape : Shape
    {
        public override void Show(Graphics graphics)
        {
            using (Pen pen = new Pen(Color.Black, 1))
            {
                graphics.DrawLine(pen, x1, y1, x2, y2);
            }
        }
    }

    public class RectShape : Shape
    {
        public override void Show(Graphics graphics)
        {
            int x = Math.Min(x1, x2);
            int y = Math.Min(y1, y2);
            int width = Math.Abs(x2 - x1);
            int height = Math.Abs(y2 - y1);

            using (Pen pen = new Pen(Color.Black, 1))
            {
                graphics.DrawRectangle(pen, x, y, width, height);
            }
        }
    }

    public class EllipseShape : Shape
    {
        public override void Show(Graphics graphics)
        {
            int rx = Math.Abs(x2 - x1);
            int ry = Math.Abs(y2 - y1);
            int x = x1 - rx;
            int y = y1 - ry;
            int width = 2 * rx;
            int height = 2 * ry;

            using (Brush brush = new SolidBrush(Color.Pink))
            using (Pen pen = new Pen(Color.Black, 1))
            {
                graphics.FillEllipse(brush, x, y, width, height);
                graphics.DrawEllipse(pen, x, y, width, height);
            }
        }
    }
}