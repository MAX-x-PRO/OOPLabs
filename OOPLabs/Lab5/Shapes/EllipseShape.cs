using OOPLabs.Lab5.Interfaces;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOPLabs.Lab5.Shapes
{
    public class EllipseShape : Shape, IEllipseShape
    {
        public override string ShapeName => "Еліпс";

        public override void Show(Graphics g, bool isPreview = false, bool isSelected = false)
        {
            this.ShowEllipse(g, x1, y1, x2, y2, isPreview, null, isSelected);
        }

        public override Shape Clone() => new EllipseShape();
    }
}
