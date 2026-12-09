using OOPLabs.Lab2;
using System;
using System.Drawing;
using System.Windows.Forms;

namespace OOPLabs.Lab3
{
    public partial class FormLab3 : Form
    {
        private ShapeObjectsEditor editorManager = new ShapeObjectsEditor();
        private bool isMouseDown = false;

        public FormLab3()
        {
            InitializeComponent();
            DoubleBuffered = true;

            MouseDown += FormLab3_MouseDown;
            MouseMove += FormLab3_MouseMove;
            MouseUp += FormLab3_MouseUp;
            Paint += FormLab3_Paint;
            Load += FormLab3_Load;
        }

        private void FormLab3_Load(object sender, EventArgs e)
        {
            Text = "Graphic editor";
        }

        private void FormLab3_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                isMouseDown = true;
                editorManager.OnLBdown(e.X, e.Y);
            }
        }

        private void FormLab3_MouseMove(object sender, MouseEventArgs e)
        {
            if (isMouseDown)
            {
                Invalidate();
            }
        }

        private void FormLab3_MouseUp(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left && isMouseDown)
            {
                isMouseDown = false;
                editorManager.OnLBup(e.X, e.Y, this);
            }
        }

        private void FormLab3_Paint(object sender, PaintEventArgs e)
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
            this.Text = "Point mode";
        }

        private void lineToolStripMenuItem_Click_1(object sender, EventArgs e)
        {
            UncheckAllMenu();
            lineToolStripMenuItem.Checked = true;
            lineToolStripMenuItem1.Checked = true;
            editorManager.StartLineEditor();
            this.Text = "Line mode";
        }

        private void rectToolStripMenuItem_Click_1(object sender, EventArgs e)
        {
            UncheckAllMenu();
            rectToolStripMenuItem.Checked = true;
            rectToolStripMenuItem1.Checked = true;
            editorManager.StartRectEditor();
            this.Text = "Rectangle mode";
        }

        private void ellipseToolStripMenuItem_Click_1(object sender, EventArgs e)
        {
            UncheckAllMenu();
            ellipseToolStripMenuItem.Checked = true;
            ellipseToolStripMenuItem1.Checked = true;
            editorManager.StartEllipseEditor();
            this.Text = "Ellipse mode";
        }

        private void aboutToolStripMenuItem_Click(object sender, EventArgs e)
        {
            using (AboutForm aboutForm = new AboutForm())
            {
                aboutForm.ShowDialog(this);
            }
        }
    }
}
