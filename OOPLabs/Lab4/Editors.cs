using System;
using System.Drawing;
using System.Windows.Forms;

namespace OOPLabs.Lab4
{
    public abstract class Editor
    {
        public abstract void OnLBdown(int x, int y);
        public abstract void OnMouseMove(int x, int y, Graphics graphics);
        public abstract Shape OnLBup(int x, int y);
        public abstract void OnPaint(Graphics graphics);
    }

    public abstract class ShapeEditor : Editor
    {
        protected int x1;
        protected int y1;
        protected int x2;
        protected int y2;
        protected bool isPainting = false;
    }

    public class PointEditor : ShapeEditor
    {
        public override void OnLBdown(int x, int y) { }

        public override Shape OnLBup(int x, int y)
        {
            PointShape shape = new PointShape();
            shape.Set(x, y, x, y);

            return shape;
        }

        public override void OnMouseMove(int x, int y, Graphics graphics) { }

        public override void OnPaint(Graphics graphics)  { }
    }

    public class LineEditor : ShapeEditor
    {
        public override void OnLBdown(int x, int y)
        {
            x1 = x; 
            x2 = x;
            y1 = y;
            y2 = y;
            isPainting = true;
        }

        public override void OnMouseMove(int x, int y, Graphics graphics)
        {
            if (!isPainting) return;

            x2 = x;
            y2 = y;

            using (
                    Pen pen = new Pen(Color.Red, 1) 
                    { 
                        DashStyle = System.Drawing.Drawing2D.DashStyle.Solid 
                    }
                )
            {
                graphics.DrawLine(pen, x1, y1, x2, y2);
            }
        }

        public override Shape OnLBup(int x, int y)
        {
            isPainting = false;

            LineShape shape = new LineShape();
            shape.Set(x1, y1, x, y);

            return shape;
        }

        public override void OnPaint(Graphics graphics) { }
    }

    public class RectEditor : ShapeEditor
    {
        public override void OnLBdown(int x, int y)
        {
            x1 = x;
            x2 = x;
            y1 = y;
            y2 = y;
            isPainting = true;
        }

        public override void OnMouseMove(int x, int y, Graphics g)
        {
            if (!isPainting) return;

            x2 = x;
            y2 = y;

            int rx = Math.Abs(x2 - x1);
            int ry = Math.Abs(y2 - y1);

            using (Pen pen = new Pen(Color.Red, 1))
            {
                g.DrawRectangle(pen, x1 - rx, y1 - ry, 2 * rx, 2 * ry);
            }
        }

        public override Shape OnLBup(int x, int y)
        {
            isPainting = false;

            RectShape shape = new RectShape();
            shape.Set(x1, y1, x, y);

            return shape;
        }

        public override void OnPaint(Graphics g) { }
    }

    public class EllipseEditor : ShapeEditor
    {
        public override void OnLBdown(int x, int y)
        {
            x1 = x;
            x2 = x;
            y1 = y;
            y2 = y;
            isPainting = true;
        }

        public override void OnMouseMove(int x, int y, Graphics g)
        {
            if (!isPainting) return;

            x2 = x;
            y2 = y;
            int rx = Math.Min(x1, x2);
            int ry = Math.Min(y1, y2);
            int width = Math.Abs(x2 - x1);
            int height = Math.Abs(y2 - y1);

            using (Pen pen = new Pen(Color.Red, 1))
            {
                g.DrawEllipse(pen, rx, ry, width, height);
            }
        }

        public override Shape OnLBup(int x, int y)
        {
            isPainting = false;

            EllipseShape shape = new EllipseShape();
            shape.Set(x1, y1, x, y);

            return shape;
        }

        public override void OnPaint(Graphics g) { }
    }
}