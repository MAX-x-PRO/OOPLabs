using System;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace OOPLabs
{
    public partial class MainForm : Form
    {
        #region Constants
        private const int WM_COMMAND = 0x0111;
        private const int WM_COPYDATA = 0x004A;
        private const int WM_CLOSE = 0x0010;

        private const int IDM_OBJ2_READY = 10001;
        private const int IDM_OBJ2_DONE = 10002;
        private const int IDM_OBJ3_READY = 10003; 
        private const int IDM_OBJ3_DONE = 10004; 
        private const int IDM_RUN_OBJ3 = 10005; 

        public const string TITLE_LAB6 = "Lab6 - Менеджер системи";
        public const string TITLE_OBJ2 = "Object2 - Генератор пар";
        public const string TITLE_OBJ3 = "Object3 - Графік функції y = f(x)";
        #endregion

        [StructLayout(LayoutKind.Sequential)]
        private struct COPYDATASTRUCT
        {
            public IntPtr dwData;
            public int cbData;
            public IntPtr lpData;
        }

        #region WinFunction import
        [DllImport("user32.dll", CharSet = CharSet.Unicode)]
        private static extern IntPtr FindWindow(string lpClassName, string lpWindowName);

        [DllImport("user32.dll")]
        private static extern IntPtr SendMessage(IntPtr hWnd, int Msg, IntPtr wParam, ref COPYDATASTRUCT lParam);

        [DllImport("user32.dll")]
        private static extern bool PostMessage(IntPtr hWnd, int Msg, IntPtr wParam, IntPtr lParam);

        [DllImport("user32.dll")]
        private static extern bool SetWindowPos(IntPtr hWnd, IntPtr hWndInsertAfter, int X, int Y, int cx, int cy, uint uFlags);

        [DllImport("user32.dll")]
        private static extern bool ShowWindow(IntPtr hWnd, int nCmdShow);

        [DllImport("user32.dll")]
        private static extern bool IsWindow(IntPtr hWnd);

        #endregion

        private enum SystemState
        {
            Idle,
            WaitObj2Start,
            WaitObj2Done,
            WaitObj3Start,
            WaitObj3Done
        }

        private SystemState _state = SystemState.Idle;
        private int[] _params = { 10, -50, 50, -100, 100 }; // nPoint, xMin, xMax, yMin, yMax
        private IntPtr _hWndObj2 = IntPtr.Zero;
        private IntPtr _hWndObj3 = IntPtr.Zero;
        private Label _lblStatus;

        public MainForm()
        {
            InitializeUI();
        }

        private void InitializeUI()
        {
            this.Text = TITLE_LAB6;
            this.Size = new Size(560, 150);
            this.StartPosition = FormStartPosition.Manual;
            this.Location = new Point(50, 30);

            MenuStrip menuStrip = new MenuStrip();
            ToolStripMenuItem workMenu = new ToolStripMenuItem("Робота");
            ToolStripMenuItem startItem = new ToolStripMenuItem("Запустити обчислення...");
            startItem.Click += StartItem_Click;
            workMenu.DropDownItems.Add(startItem);

            ToolStripMenuItem exitItem = new ToolStripMenuItem("Вихід");
            exitItem.Click += (s, e) => this.Close();
            workMenu.DropDownItems.Add(exitItem);

            menuStrip.Items.Add(workMenu);
            this.MainMenuStrip = menuStrip;
            this.Controls.Add(menuStrip);

            _lblStatus = new Label
            {
                Location = new Point(15, 40),
                AutoSize = true,
                Font = new Font("Segoe UI", 10f)
            };
            this.Controls.Add(_lblStatus);
            UpdateStatusText();
        }

        private void UpdateStatusText()
        {
            string stateText = _state == SystemState.Idle
                ? "Готовий"
                : "Виконання обміну повідомленнями...";

            _lblStatus.Text = $"Параметри: nPoint = {_params[0]}, " +
                                $"X = [{_params[1]}; {_params[2]}], Y = [{_params[3]}; {_params[4]}] | " +
                                $"Стан: {stateText}";
        }

        private void StartItem_Click(object sender, EventArgs e)
        {
            using (ParamsForm dlg = new ParamsForm(_params))
            {
                if (dlg.ShowDialog(this) == DialogResult.OK)
                {
                    _params = dlg.Parameters;
                    StartWorkflow();
                }
            }
        }

        private void StartWorkflow()
        {
            _hWndObj2 = FindWindow(null, TITLE_OBJ2);
            if (_hWndObj2 != IntPtr.Zero)
            {
                _state = SystemState.WaitObj2Done;
                SendParamsToObject2(_hWndObj2);
            }
            else
            {
                _state = SystemState.WaitObj2Start;
                LaunchProcess("Object2.exe");
            }
            UpdateStatusText();
        }

        private void ProceedToObject3()
        {
            _hWndObj3 = FindWindow(null, TITLE_OBJ3);
            if (_hWndObj3 != IntPtr.Zero)
            {
                _state = SystemState.WaitObj3Done;
                PostMessage(_hWndObj3, WM_COMMAND, (IntPtr)IDM_RUN_OBJ3, this.Handle);
            }
            else
            {
                _state = SystemState.WaitObj3Start;
                LaunchProcess("Object3.exe");
            }
            UpdateStatusText();
        }

        private void LaunchProcess(string exeName)
        {
            string fullPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, exeName);
            if (File.Exists(fullPath))
            {
                Process.Start(fullPath);
            }
            else
            {
                MessageBox.Show($"Не знайдено файл {exeName} у папці:\n{AppDomain.CurrentDomain.BaseDirectory}",
                    "Помилка запуску", MessageBoxButtons.OK, MessageBoxIcon.Error);
                _state = SystemState.Idle;
            }
        }

        private void SendParamsToObject2(IntPtr hWndDest)
        {
            int byteSize = _params.Length * sizeof(int);
            IntPtr ptr = Marshal.AllocHGlobal(byteSize);
            try
            {
                Marshal.Copy(_params, 0, ptr, _params.Length);

                COPYDATASTRUCT cds = new COPYDATASTRUCT
                {
                    dwData = (IntPtr)1,
                    cbData = byteSize,
                    lpData = ptr
                };

                SendMessage(hWndDest, WM_COPYDATA, this.Handle, ref cds);
            }
            finally
            {
                Marshal.FreeHGlobal(ptr);
            }
        }

        private void ArrangeWindows()
        {
            Rectangle workArea = Screen.PrimaryScreen.WorkingArea;
            int topHeight = 135;
            int bottomHeight = workArea.Height - topHeight;
            int halfWidth = workArea.Width / 2;

            this.Location = new Point(workArea.Left, workArea.Top);
            this.Size = new Size(workArea.Width, topHeight);

            if (_hWndObj2 != IntPtr.Zero && IsWindow(_hWndObj2))
            {
                ShowWindow(_hWndObj2, 9);
                SetWindowPos(_hWndObj2, IntPtr.Zero,
                    workArea.Left, workArea.Top + topHeight,
                    halfWidth, bottomHeight, 0x0010);
            }

            if (_hWndObj3 != IntPtr.Zero && IsWindow(_hWndObj3))
            {
                ShowWindow(_hWndObj3, 9);
                SetWindowPos(_hWndObj3, IntPtr.Zero,
                    workArea.Left + halfWidth, workArea.Top + topHeight,
                    workArea.Width - halfWidth, bottomHeight, 0x0010);
            }

            this.Activate();
        }

        protected override void WndProc(ref Message m)
        {
            if (m.Msg == WM_COMMAND)
            {
                int cmdId = m.WParam.ToInt32() & 0xFFFF;
                switch (cmdId)
                {
                    case IDM_OBJ2_READY:
                        _hWndObj2 = m.LParam;
                        if (_state == SystemState.WaitObj2Start)
                        {
                            _state = SystemState.WaitObj2Done;
                            SendParamsToObject2(_hWndObj2);
                            UpdateStatusText();
                        }
                        break;

                    case IDM_OBJ2_DONE:
                        _hWndObj2 = m.LParam;
                        if (_state == SystemState.WaitObj2Done)
                        {
                            ProceedToObject3();
                        }
                        break;

                    case IDM_OBJ3_READY:
                        _hWndObj3 = m.LParam;
                        if (_state == SystemState.WaitObj3Start)
                        {
                            _state = SystemState.WaitObj3Done;
                            PostMessage(_hWndObj3, WM_COMMAND, (IntPtr)IDM_RUN_OBJ3, this.Handle);
                            UpdateStatusText();
                        }
                        break;

                    case IDM_OBJ3_DONE:
                        _hWndObj3 = m.LParam;
                        _state = SystemState.Idle;
                        ArrangeWindows();
                        UpdateStatusText();
                        break;
                }
            }
            base.WndProc(ref m);
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            IntPtr h2 = FindWindow(null, TITLE_OBJ2);
            if (h2 != IntPtr.Zero) PostMessage(h2, WM_CLOSE, IntPtr.Zero, IntPtr.Zero);

            IntPtr h3 = FindWindow(null, TITLE_OBJ3);
            if (h3 != IntPtr.Zero) PostMessage(h3, WM_CLOSE, IntPtr.Zero, IntPtr.Zero);

            base.OnFormClosing(e);
        }
    }
}