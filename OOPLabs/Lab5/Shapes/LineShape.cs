using OOPLabs.Lab5.Interfaces;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOPLabs.Lab5.Shapes
{
    public class LineShape : Shape, ILineShape
    {
        public override string ShapeName => "Лінія";

        public override void Show(Graphics g, bool isPreview = false, bool isSelected = false)
        {
            this.ShowLine(g, x1, y1, x2, y2, isPreview, isSelected);
        }

        public override Shape Clone() => new LineShape();
    }
}
