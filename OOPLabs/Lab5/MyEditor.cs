using OOPLabs.Lab5.Shapes;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Text;
using System.Windows.Forms;

namespace OOPLabs.Lab5
{
    public class MyEditor
    {
        private static MyEditor instance = null;

        private MyEditor() { }

        public static MyEditor GetInstance()
        {
            if (instance == null)
            {
                instance = new MyEditor();
            }
            return instance;
        }

        public static void DestroyInstance()
        {
            if (instance != null)
            {
                Array.Clear(instance.shapes, 0, instance.shapes.Length);
                instance.count = 0;
                instance = null;
            }
        }

        private Shape[] shapes = new Shape[115];
        private int count = 0;
        private int selectedIndex = -1;

        private Shape currentPrototype;
        private Shape activeShape;
        private int startX, startY;

        private readonly Dictionary<string, Shape> prototypes = new Dictionary<string, Shape>();

        public event Action<Shape> ShapeAdded;
        public event Action ShapesCleared;
        public event Action<int> ShapeRemoved;

        public void RegisterPrototype(Shape prototype)
        {
            if (prototype != null)
            {
                prototypes[prototype.GetType().Name] = prototype;
            }
        }

        public void Start(Shape prototype)
        {
            currentPrototype = prototype;
            RegisterPrototype(prototype);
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

            ShapeAdded?.Invoke(activeShape);

            activeShape = null;
            control.Invalidate();
        }

        public void OnPaint(Graphics g)
        {
            for (int i = 0; i < count; i++)
            {
                bool isSelected = (i == selectedIndex);
                shapes[i]?.Show(g, isPreview: false, isSelected: isSelected);
            }
        }

        public void SelectShapeAt(int index)
        {
            if (index >= 0 && index < count)
                selectedIndex = index;
            else
                selectedIndex = -1;
        }

        public void RemoveShapeAt(int index)
        {
            if (index < 0 || index >= count) return;

            for (int i = index; i < count - 1; i++)
            {
                shapes[i] = shapes[i + 1];
            }

            shapes[count - 1] = null;
            count--;
            selectedIndex = -1;

            ShapeRemoved?.Invoke(index);
        }

        public void Clear()
        {
            Array.Clear(shapes, 0, shapes.Length);
            count = 0;
            selectedIndex = -1;
            activeShape = null;

            ShapesCleared?.Invoke();
        }

        public void SaveToFile(string filePath)
        {
            using (StreamWriter writer = new StreamWriter(filePath, false, Encoding.UTF8))
            {
                for (int i = 0; i < count; i++)
                {
                    if (shapes[i] != null)
                    {
                        writer.WriteLine(shapes[i].Serialize());
                    }
                }
            }
        }

        public void LoadFromFile(string filePath)
        {
            Array.Clear(shapes, 0, shapes.Length);
            count = 0;
            selectedIndex = -1;
            ShapesCleared?.Invoke();

            string[] lines = File.ReadAllLines(filePath, Encoding.UTF8);    
            foreach (string line in lines)
            {
                if (string.IsNullOrWhiteSpace(line)) continue;

                string[] parts = line.Split('\t');
                if (parts.Length != 5) continue;

                string typeName = parts[0];
                if (prototypes.TryGetValue(typeName, out Shape prototype) &&
                    int.TryParse(parts[1], out int x1) &&
                    int.TryParse(parts[2], out int y1) &&
                    int.TryParse(parts[3], out int x2) &&
                    int.TryParse(parts[4], out int y2) &&
                    count < shapes.Length)
                {
                    Shape loadedShape = prototype.Clone();
                    loadedShape.Set(x1, y1, x2, y2);
                    shapes[count++] = loadedShape;
                    ShapeAdded?.Invoke(loadedShape);
                }
            }
        }
    }
}