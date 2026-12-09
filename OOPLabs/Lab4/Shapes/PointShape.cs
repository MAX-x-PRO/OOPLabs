using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOPLabs.Lab4.Shapes
{
    public class PointShape : Shape
    {
        public override void Show(Graphics g, bool isPreview = false)
        {
            using (Brush brush = new SolidBrush(Color.Black))
            {
                g.FillRectangle(brush, x1 - 3, y1 - 3, 5, 5);
            }
        }

        public override Shape Clone() => new PointShape();
    }
}
