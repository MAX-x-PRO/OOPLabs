using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace OOPLabs.Lab2
{
    public partial class FormLab2 : Form
    {
        private ShapeObjectsEditor editorManager = new ShapeObjectsEditor();
        private bool isMouseDown = false;

        public FormLab2()
        {
            InitializeComponent();
            DoubleBuffered = true;

            this.MouseDown += FormLab2_MouseDown;
            this.MouseMove += FormLab2_MouseMove;
            this.MouseUp += FormLab2_MouseUp;
            this.Paint += FormLab2_Paint;
        }

        private void FormLab2_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                isMouseDown = true;
                editorManager.OnLBdown(e.X, e.Y);
            }
        }

        private void FormLab2_MouseMove(object sender, MouseEventArgs e)
        {
            if (isMouseDown)
            {
                Invalidate();
            }
        }

        private void FormLab2_MouseUp(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left && isMouseDown)
            {
                isMouseDown = false;
                editorManager.OnLBup(e.X, e.Y, this);
            }
        }

        private void FormLab2_Paint(object sender, PaintEventArgs e)
        {
            editorManager.OnPaint(e.Graphics);
  
            if (isMouseDown)
            {
                Point p = PointToClient(Cursor.Position);
                editorManager.OnMouseMove(p.X, p.Y, e.Graphics);
            }
        }

        private void UncheckAllMenu()
        {
            pointToolStripMenuItem.Checked = false;
            lineToolStripMenuItem.Checked = false;
            rectToolStripMenuItem.Checked = false;
            ellipseToolStripMenuItem.Checked = false;
            pointToolStripMenuItem1.Checked = false;
            lineToolStripMenuItem1.Checked = false;
            rectToolStripMenuItem1.Checked = false;
            ellipseToolStripMenuItem1.Checked = false;
        }

        private void pointToolStripMenuItem_Click_1(object sender, EventArgs e)
        {
            UncheckAllMenu();
            pointToolStripMenuItem.Checked = true;
            pointToolStripMenuItem1.Checked = true;
            editorManager.StartPointEditor();
        }

        private void lineToolStripMenuItem_Click_1(object sender, EventArgs e)
        {
            UncheckAllMenu();
            lineToolStripMenuItem.Checked = true;
            lineToolStripMenuItem1.Checked = true;
            editorManager.StartLineEditor();

        }

        private void rectToolStripMenuItem_Click_1(object sender, EventArgs e)
        {
            UncheckAllMenu();
            rectToolStripMenuItem.Checked = true;
            rectToolStripMenuItem1.Checked = true;
            editorManager.StartRectEditor();
        }

        private void ellipseToolStripMenuItem_Click_1(object sender, EventArgs e)
        {
            UncheckAllMenu();
            ellipseToolStripMenuItem.Checked = true;
            ellipseToolStripMenuItem1.Checked = true;
            editorManager.StartEllipseEditor();
        }

        private void aboutToolStripMenuItem_Click(object sender, EventArgs e)
        {
            using (AboutForm aboutForm = new AboutForm())
            {
                aboutForm.ShowDialog();
            }
        }
    }
}
