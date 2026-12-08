using System;
using System.Drawing;
using System.Windows.Forms;

namespace OOPLabs.Lab2
{
    public class ShapeObjectsEditor
    {
        private Shape[] shapes = new Shape[104];
        private int count = 0;
        private ShapeEditor currentEditor;

        public ShapeObjectsEditor()
        {
            StartPointEditor();
        }

        public void StartPointEditor() => currentEditor = new PointEditor();
        public void StartLineEditor() => currentEditor = new LineEditor();
        public void StartRectEditor() => currentEditor = new RectEditor();
        public void StartEllipseEditor() => currentEditor = new EllipseEditor();

        public void OnLBdown(int x, int y) => currentEditor?.OnLBdown(x, y);

        public void OnMouseMove(int x, int y, Graphics g) => currentEditor?.OnMouseMove(x, y, g);

        public void OnLBup(int x, int y, Control control)
        {
            if (currentEditor != null && count < shapes.Length)
            {
                Shape newShape = currentEditor.OnLBup(x, y);
                if (newShape != null)
                {
                    shapes[count++] = newShape;
                    control.Invalidate();
                }
            }
        }

        public void OnPaint(Graphics graphics)
        {
            for (int i = 0; i < count; i++)
            {
                shapes[i]?.Show(graphics);
            }
        }
    }
}