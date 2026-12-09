using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace OOPLabs.Lab5
{
    public partial class MyTableForm : Form
    {
        public event Action<int> RowSelected;
        public event Action<int> RowDeleted;
        public event Action<bool> VisibilityChanged;
        public event Action ClearRequested;

        private bool isInternalUpdate = false;

        public MyTableForm()
        {
            InitializeComponent();
            SetupGrid();
        }

        private void SetupGrid()
        {
            this.Text = "Таблиця об'єктів";
            this.FormBorderStyle = FormBorderStyle.SizableToolWindow;
            this.ShowInTaskbar = false;

            dgvShapes.AllowUserToAddRows = false;
            dgvShapes.AllowUserToDeleteRows = false;
            dgvShapes.ReadOnly = true;
            dgvShapes.MultiSelect = false;
            dgvShapes.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvShapes.RowHeadersVisible = false;
            dgvShapes.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            if (dgvShapes.Columns.Count == 0)
            {
                dgvShapes.Columns.Add("colName", "Назва");
                dgvShapes.Columns.Add("colX1", "x1");
                dgvShapes.Columns.Add("colY1", "y1");
                dgvShapes.Columns.Add("colX2", "x2");
                dgvShapes.Columns.Add("colY2", "y2");
            }

            dgvShapes.SelectionChanged += DgvShapes_SelectionChanged;
            dgvShapes.KeyDown += DgvShapes_KeyDown;
            this.FormClosing += MyTableForm_FormClosing;
        }

        public void AddRow(string name, int x1, int y1, int x2, int y2)
        {
            isInternalUpdate = true;
            dgvShapes.Rows.Add(name, x1, y1, x2, y2);
            dgvShapes.ClearSelection();
            isInternalUpdate = false;
        }

        public void ClearTable()
        {
            isInternalUpdate = true;
            dgvShapes.Rows.Clear();
            isInternalUpdate = false;
        }

        public void RemoveRow(int index)
        {
            if (index >= 0 && index < dgvShapes.Rows.Count)
            {
                isInternalUpdate = true;
                dgvShapes.Rows.RemoveAt(index);
                dgvShapes.ClearSelection();
                isInternalUpdate = false;
            }
        }

        private void DgvShapes_SelectionChanged(object sender, EventArgs e)
        {
            if (isInternalUpdate) return;

            if (dgvShapes.SelectedRows.Count > 0)
            {
                int index = dgvShapes.SelectedRows[0].Index;
                RowSelected?.Invoke(index);
            }
            else
            {
                RowSelected?.Invoke(-1);
            }
        }

        private void DgvShapes_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Delete && dgvShapes.SelectedRows.Count > 0)
            {
                int index = dgvShapes.SelectedRows[0].Index;
                RowDeleted?.Invoke(index);
                e.Handled = true;
            }
        }

        private void MyTableForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (e.CloseReason == CloseReason.UserClosing)
            {
                e.Cancel = true;
                this.Hide();
                VisibilityChanged?.Invoke(false);
            }
        }

        private void closeBtn_Click(object sender, EventArgs e)
        {
            this.Hide();
        }

        private void clearBtn_Click(object sender, EventArgs e)
        {
            ClearRequested?.Invoke();
        }
    }
}
