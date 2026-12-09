using System;
using System.Collections.Generic;
using System.Drawing;
using System.Runtime.InteropServices;
using System.Text;
using System.Windows.Forms;

namespace Object2
{
    public partial class MainForm : Form
    {
        private const int WM_COMMAND = 0x0111;
        private const int WM_COPYDATA = 0x004A;

        private const int IDM_OBJ2_READY = 10001;
        private const int IDM_OBJ2_DONE = 10002;

        private const string TITLE_LAB6 = "Lab6 - Менеджер системи";
        private const string TITLE_OBJ2 = "Object2 - Генератор пар";

        [StructLayout(LayoutKind.Sequential)]
        private struct COPYDATASTRUCT
        {
            public IntPtr dwData;
            public int cbData;
            public IntPtr lpData;
        }

        [DllImport("user32.dll", CharSet = CharSet.Unicode)]
        private static extern IntPtr FindWindow(string lpClassName, string lpWindowName);

        [DllImport("user32.dll")]
        private static extern bool PostMessage(IntPtr hWnd, int Msg, IntPtr wParam, IntPtr lParam);

        private readonly List<Point> _points = new List<Point>();
        private readonly Random _rnd = new Random();

        public MainForm()
        {
            this.Text = TITLE_OBJ2;
            this.Size = new Size(480, 450);
            this.DoubleBuffered = true;
            this.ResizeRedraw = true;
        }

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            IntPtr hWndLab6 = FindWindow(null, TITLE_LAB6);
            if (hWndLab6 != IntPtr.Zero)
            {
                PostMessage(hWndLab6, WM_COMMAND, (IntPtr)IDM_OBJ2_READY, this.Handle);
            }
        }

        private void GenerateAndCopyToClipboard(int nPoint, int xMin, int xMax, int yMin, int yMax)
        {
            _points.Clear();
            StringBuilder sb = new StringBuilder();

            for (int i = 0; i < nPoint; i++)
            {
                int x = _rnd.Next(xMin, xMax + 1);
                int y = _rnd.Next(yMin, yMax + 1);
                _points.Add(new Point(x, y));

                sb.AppendLine($"{x}\t{y}");
            }

            if (sb.Length > 0)
            {
                Clipboard.SetText(sb.ToString());
            }

            this.Invalidate();
        }

        protected override void WndProc(ref Message m)
        {
            if (m.Msg == WM_COPYDATA)
            {
                IntPtr hWndLab6 = m.WParam;
                COPYDATASTRUCT cds = Marshal.PtrToStructure<COPYDATASTRUCT>(m.LParam);

                if (cds.cbData >= 5 * sizeof(int))
                {
                    int[] p = new int[5];
                    Marshal.Copy(cds.lpData, p, 0, 5);

                    GenerateAndCopyToClipboard(p[0], p[1], p[2], p[3], p[4]);

                    if (hWndLab6 != IntPtr.Zero)
                    {
                        PostMessage(hWndLab6, WM_COMMAND, (IntPtr)IDM_OBJ2_DONE, this.Handle);
                    }
                }
                m.Result = (IntPtr)1;
                return;
            }
            base.WndProc(ref m);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            Graphics g = e.Graphics;

            using (Font font = new Font("Consolas", 10f))
            {
                if (_points.Count == 0)
                {
                    g.DrawString("Очікування параметрів від програми Lab6...", font, Brushes.Black, 15, 15);
                    return;
                }

                g.DrawString($"Згенеровано {_points.Count} пар (x, y) та скопійовано у Clipboard:",
                    font, Brushes.DarkBlue, 15, 10);

                int rowHeight = 20;
                int colWidth = 140;
                int maxRows = Math.Max(1, (this.ClientSize.Height - 50) / rowHeight);

                for (int i = 0; i < _points.Count; i++)
                {
                    int col = i / maxRows;
                    int row = i % maxRows;
                    int xPos = 15 + col * colWidth;
                    int yPos = 40 + row * rowHeight;

                    if (xPos + colWidth > this.ClientSize.Width) break;

                    string text = $"{i + 1,2}) ({_points[i].X}; {_points[i].Y})";
                    g.DrawString(text, font, Brushes.Black, xPos, yPos);
                }
            }
        }
    }
}