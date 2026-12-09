using OOPLabs.Lab5.Interfaces;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOPLabs.Lab5.Shapes
{
    public class LineOOShape : LineShape, IEllipseShape
    {
        private const int Radius = 10;

        public override string ShapeName => "Лінія з кружечками";

        public override void Show(Graphics g, bool isPreview = false, bool isSelected = false)
        {
            base.Show(g, isPreview, isSelected);
            this.ShowEllipse(g, x1 - Radius, y1 - Radius, x1 + Radius, y1 + Radius, isPreview, Brushes.LightPink, isSelected);
            this.ShowEllipse(g, x2 - Radius, y2 - Radius, x2 + Radius, y2 + Radius, isPreview, Brushes.LightPink, isSelected);
        }

        public override Shape Clone() => new LineOOShape();
    }
}
