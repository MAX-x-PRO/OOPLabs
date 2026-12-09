using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using OOPLabs.Lab5.Interfaces;

namespace OOPLabs.Lab5.Shapes
{
    public static class ShapeDrawingExtensions
    {
        public static void ShowLine(this ILineShape shape, Graphics g, int x1, int y1, int x2, int y2, bool isPreview = false, bool isSelected = false)
        {
            Color color = isSelected ? Color.Red : Color.Black;
            float width = isSelected ? 4f : 3f;

            using (Pen pen = new Pen(color, width))
            {
                if (isPreview)
                    pen.DashStyle = DashStyle.Dash;

                g.DrawLine(pen, x1, y1, x2, y2);
            }
        }

        public static void ShowEllipse(this IEllipseShape shape, Graphics g, int x1, int y1, int x2, int y2, bool isPreview = false, Brush fillBrush = null, bool isSelected = false)
        {
            int x = Math.Min(x1, x2);
            int y = Math.Min(y1, y2);
            int width = Math.Abs(x2 - x1);
            int height = Math.Abs(y2 - y1);

            if (!isPreview && fillBrush != null)
            {
                g.FillEllipse(fillBrush, x, y, width, height);
            }

            Color color = isSelected ? Color.Red : Color.Black;
            float penWidth = isSelected ? 4f : 3f;

            using (Pen pen = new Pen(color, penWidth))
            {
                if (isPreview)
                    pen.DashStyle = DashStyle.Dash;

                g.DrawEllipse(pen, x, y, width, height);
            }
        }
    }
}
