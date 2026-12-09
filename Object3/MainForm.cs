using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace Object3
{
    public partial class MainForm : Form
    {
        private const int WM_COMMAND = 0x0111;

        private const int IDM_OBJ3_READY = 10003;
        private const int IDM_OBJ3_DONE = 10004;
        private const int IDM_RUN_OBJ3 = 10005;

        private const string TITLE_LAB6 = "Lab6 - Менеджер системи";
        private const string TITLE_OBJ3 = "Object3 - Графік функції y = f(x)";

        [DllImport("user32.dll", CharSet = CharSet.Unicode)]
        private static extern IntPtr FindWindow(string lpClassName, string lpWindowName);

        [DllImport("user32.dll")]
        private static extern bool PostMessage(IntPtr hWnd, int Msg, IntPtr wParam, IntPtr lParam);

        private readonly List<Point> _plotPoints = new List<Point>();

        public MainForm()
        {
            this.Text = TITLE_OBJ3;
            this.Size = new Size(520, 450);
            this.DoubleBuffered = true;
            this.ResizeRedraw = true;
        }

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            IntPtr hWndLab6 = FindWindow(null, TITLE_LAB6);
            if (hWndLab6 != IntPtr.Zero)
            {
                PostMessage(hWndLab6, WM_COMMAND, (IntPtr)IDM_OBJ3_READY, this.Handle);
            }
        }

        private void LoadAndSortFromClipboard()
        {
            _plotPoints.Clear();

            if (Clipboard.ContainsText())
            {
                string rawText = Clipboard.GetText();
                string[] lines = rawText.Split(new[] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries);

                foreach (string line in lines)
                {
                    string[] parts = line.Split(new[] { '\t', ' ' }, StringSplitOptions.RemoveEmptyEntries);
                    if (parts.Length >= 2 &&
                        int.TryParse(parts[0], out int x) &&
                        int.TryParse(parts[1], out int y))
                    {
                        _plotPoints.Add(new Point(x, y));
                    }
                }
            }

            _plotPoints.Sort((a, b) => a.X != b.X ? a.X.CompareTo(b.X) : a.Y.CompareTo(b.Y));

            this.Invalidate();
        }

        protected override void WndProc(ref Message m)
        {
            if (m.Msg == WM_COMMAND)
            {
                int cmdId = m.WParam.ToInt32() & 0xFFFF;
                if (cmdId == IDM_RUN_OBJ3)
                {
                    IntPtr hWndLab6 = m.LParam;
                    LoadAndSortFromClipboard();

                    if (hWndLab6 != IntPtr.Zero)
                    {
                        PostMessage(hWndLab6, WM_COMMAND, (IntPtr)IDM_OBJ3_DONE, this.Handle);
                    }
                }
            }
            base.WndProc(ref m);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            using (Font font = new Font("Segoe UI", 9f))
            {
                if (_plotPoints.Count == 0)
                {
                    g.DrawString("Очікування даних із Clipboard від Object2...", font, Brushes.Black, 15, 15);
                    return;
                }

                int padLeft = 60, padRight = 35, padTop = 35, padBottom = 45;
                int plotW = this.ClientSize.Width - padLeft - padRight;
                int plotH = this.ClientSize.Height - padTop - padBottom;
                if (plotW < 50 || plotH < 50) return;

                int minX = _plotPoints[0].X;
                int maxX = _plotPoints[_plotPoints.Count - 1].X;
                int minY = _plotPoints[0].Y;
                int maxY = _plotPoints[0].Y;

                foreach (Point pt in _plotPoints)
                {
                    if (pt.Y < minY) minY = pt.Y;
                    if (pt.Y > maxY) maxY = pt.Y;
                }

                if (minX == maxX) { minX -= 1; maxX += 1; }
                if (minY == maxY) { minY -= 1; maxY += 1; }

                float ToScreenX(double x) => padLeft + (float)((x - minX) * plotW / (maxX - minX));
                float ToScreenY(double y) => padTop + plotH - (float)((y - minY) * plotH / (maxY - minY));

                float axisY_X = (minX <= 0 && maxX >= 0) ? ToScreenX(0) : padLeft;
                float axisX_Y = (minY <= 0 && maxY >= 0) ? ToScreenY(0) : (padTop + plotH);

                using (Pen axisPen = new Pen(Color.Black, 1.8f))
                {
                    axisPen.CustomEndCap = new AdjustableArrowCap(4, 5);
                    g.DrawLine(axisPen, padLeft - 10, axisX_Y, padLeft + plotW + 15, axisX_Y);
                    g.DrawLine(axisPen, axisY_X, padTop + plotH + 10, axisY_X, padTop - 15);
                }

                g.DrawString("X", font, Brushes.Black, padLeft + plotW + 16, axisX_Y - 8);
                g.DrawString("Y", font, Brushes.Black, axisY_X + 8, padTop - 20);

                int ticks = 5;
                using (Pen tickPen = new Pen(Color.Black, 1f))
                {
                    for (int i = 0; i <= ticks; i++)
                    {
                        double valX = minX + (maxX - minX) * i / (double)ticks;
                        float sx = ToScreenX(valX);
                        g.DrawLine(tickPen, sx, axisX_Y - 4, sx, axisX_Y + 4);
                        g.DrawString($"{valX:0}", font, Brushes.Black, sx - 12, axisX_Y + 6);

                        double valY = minY + (maxY - minY) * i / (double)ticks;
                        float sy = ToScreenY(valY);
                        g.DrawLine(tickPen, axisY_X - 4, sy, axisY_X + 4, sy);
                        g.DrawString($"{valY:0}", font, Brushes.Black, axisY_X - 45, sy - 7);
                    }
                }

                PointF[] screenPts = new PointF[_plotPoints.Count];
                for (int i = 0; i < _plotPoints.Count; i++)
                {
                    screenPts[i] = new PointF(ToScreenX(_plotPoints[i].X), ToScreenY(_plotPoints[i].Y));
                }

                if (screenPts.Length > 1)
                {
                    using (Pen graphPen = new Pen(Color.RoyalBlue, 2f))
                    {
                        g.DrawLines(graphPen, screenPts);
                    }
                }

                foreach (PointF sp in screenPts)
                {
                    g.FillEllipse(Brushes.Crimson, sp.X - 3.5f, sp.Y - 3.5f, 7f, 7f);
                }
            }
        }
    }
}