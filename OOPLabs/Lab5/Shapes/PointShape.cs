using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOPLabs.Lab5.Shapes
{
    public class PointShape : Shape
    {
        public override string ShapeName => "Крапка";

        public override void Show(Graphics g, bool isPreview = false, bool isSelected = false)
        {
            Color color = isSelected ? Color.Red : Color.Black;
            int size = isSelected ? 7 : 5;
            int offset = size / 2;

            using (Brush brush = new SolidBrush(color))
            {
                g.FillRectangle(brush, x1 - offset, y1 - offset, size, size);
            }
        }

        public override Shape Clone() => new PointShape();
    }
}
