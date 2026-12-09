using OOPLabs.Lab4.Shapes;
using System;
using System.Drawing;
using System.Windows.Forms;

namespace OOPLabs.Lab4
{
    public class MyEditor : IDisposable
    {
        private Shape[] shapes = new Shape[115];
        private int count = 0;

        private Shape currentPrototype;
        private Shape activeShape;
        private int startX, startY;

        public void Start(Shape prototype)
        {
            currentPrototype = prototype;
        }

        public void OnLBdown(int x, int y)
        {
            if (currentPrototype == null || count >= shapes.Length) return;

            startX = x;
            startY = y;
            activeShape = currentPrototype.Clone();
            activeShape.Set(startX, startY, x, y);
        }

        public void OnMouseMove(int x, int y, Graphics g)
        {
            if (activeShape == null) return;

            activeShape.Set(startX, startY, x, y);
            activeShape.Show(g, isPreview: true);
        }

        public void OnLBup(int x, int y, Control control)
        {
            if (activeShape == null) return;

            activeShape.Set(startX, startY, x, y);
            shapes[count++] = activeShape;
            activeShape = null;

            control.Invalidate();
        }

        public void OnPaint(Graphics g)
        {
            for (int i = 0; i < count; i++)
            {
                shapes[i]?.Show(g, isPreview: false);
            }
        }

        public void Dispose()
        {
            Array.Clear(shapes, 0, shapes.Length);
            count = 0;
            activeShape = null;
            currentPrototype = null;
        }
    }
}