using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOPLabs.Lab5.Shapes
{
    public class RectShape : Shape
    {
        public override string ShapeName => "Прямокутник";

        protected virtual Brush GetFillBrush() => new SolidBrush(Color.White);

        public override void Show(Graphics g, bool isPreview = false, bool isSelected = false)
        {
            int rx = Math.Abs(x2 - x1);
            int ry = Math.Abs(y2 - y1);
            int x = x1 - rx;
            int y = y1 - ry;
            int width = 2 * rx;
            int height = 2 * ry;

            if (!isPreview)
            {
                using (Brush brush = GetFillBrush())
                {
                    if (brush != null)
                        g.FillRectangle(brush, x, y, width, height);
                }
            }

            Color color = isSelected ? Color.Red : Color.Black;
            float penWidth = isSelected ? 4f : 3f;

            using (Pen pen = new Pen(color, penWidth))
            {
                if (isPreview)
                    pen.DashStyle = DashStyle.Dash;

                g.DrawRectangle(pen, x, y, width, height);
            }
        }

        public override Shape Clone() => new RectShape();
    }
}
