using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using OOPLabs.Lab4.Interfaces;

namespace OOPLabs.Lab4.Shapes
{
    public static class ShapeDrawingExtensions
    {
        public static void ShowLine(this ILineShape shape, Graphics g, int x1, int y1, int x2, int y2, bool isPreview = false)
        {
            using (Pen pen = new Pen(Color.Black, 3))
            {
                if (isPreview)
                    pen.DashStyle = DashStyle.Dash;

                g.DrawLine(pen, x1, y1, x2, y2);
            }
        }

        public static void ShowEllipse(this IEllipseShape shape, Graphics g, int x1, int y1, int x2, int y2, bool isPreview = false, Brush fillBrush = null)
        {
            int x = Math.Min(x1, x2);
            int y = Math.Min(y1, y2);
            int width = Math.Abs(x2 - x1);
            int height = Math.Abs(y2 - y1);

            if (!isPreview && fillBrush != null)
            {
                g.FillEllipse(fillBrush, x, y, width, height);
            }

            using (Pen pen = new Pen(Color.Black, 3))
            {
                if (isPreview)
                    pen.DashStyle = DashStyle.Dash;

                g.DrawEllipse(pen, x, y, width, height);
            }
        }
    }
}
