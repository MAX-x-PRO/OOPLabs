using OOPLabs.Lab4.Interfaces;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOPLabs.Lab4.Shapes
{
    public class LineShape : Shape, ILineShape
    {
        public override void Show(Graphics g, bool isPreview = false)
        {
            this.ShowLine(g, x1, y1, x2, y2, isPreview);
        }

        public override Shape Clone() => new LineShape();
    }
}
