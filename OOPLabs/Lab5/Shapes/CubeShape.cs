using OOPLabs.Lab5.Interfaces;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOPLabs.Lab5.Shapes
{
    public class CubeShape : RectShape, ILineShape
    {
        public override string ShapeName => "Куб";

        protected override Brush GetFillBrush() => null;

        public override void Show(Graphics g, bool isPreview = false, bool isSelected = false)
        {
            int rx = Math.Abs(x2 - x1);
            int ry = Math.Abs(y2 - y1);
            int dx = rx / 2;
            int dy = -ry / 2;

            int origX1 = x1, origY1 = y1, origX2 = x2, origY2 = y2;

            base.Show(g, isPreview, isSelected);

            Set(origX1 + dx, origY1 + dy, origX2 + dx, origY2 + dy);
            base.Show(g, isPreview, isSelected);

            Set(origX1, origY1, origX2, origY2);

            this.ShowLine(g, origX1 - rx, origY1 - ry, origX1 - rx + dx, origY1 - ry + dy, isPreview, isSelected);
            this.ShowLine(g, origX1 + rx, origY1 - ry, origX1 + rx + dx, origY1 - ry + dy, isPreview, isSelected);
            this.ShowLine(g, origX1 + rx, origY1 + ry, origX1 + rx + dx, origY1 + ry + dy, isPreview, isSelected);
            this.ShowLine(g, origX1 - rx, origY1 + ry, origX1 - rx + dx, origY1 + ry + dy, isPreview, isSelected);
        }

        public override Shape Clone() => new CubeShape();
    }
}
