using OOPLabs.Lab4.Interfaces;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOPLabs.Lab4.Shapes
{
    public class LineOOShape : LineShape, IEllipseShape
    {
        private const int Radius = 10;

        public override void Show(Graphics g, bool isPreview = false)
        {
            base.Show(g, isPreview);

            this.ShowEllipse(g, x1 - Radius, y1 - Radius, x1 + Radius, y1 + Radius, isPreview, Brushes.LightPink);
            this.ShowEllipse(g, x2 - Radius, y2 - Radius, x2 + Radius, y2 + Radius, isPreview, Brushes.LightPink);
        }

        public override Shape Clone() => new LineOOShape();
    }
}
