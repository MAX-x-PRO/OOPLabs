using System.Drawing;

namespace OOPLabs.Lab5.Shapes
{
    public abstract class Shape
    {
        protected int x1, y1, x2, y2;

        public int X1 => x1;
        public int Y1 => y1;
        public int X2 => x2;
        public int Y2 => y2;

        public abstract string ShapeName { get; }

        public void Set(int x1, int y1, int x2, int y2)
        {
            this.x1 = x1;
            this.y1 = y1;
            this.x2 = x2;
            this.y2 = y2;
        }

        public abstract void Show(Graphics g, bool isPreview = false, bool isSelected = false);

        public abstract Shape Clone();

        public virtual string Serialize()
        {
            return $"{GetType().Name}\t{x1}\t{y1}\t{x2}\t{y2}";
        }
    }
}
