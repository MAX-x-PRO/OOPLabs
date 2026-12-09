using OOPLabs.Lab4.Shapes;
using System;
using System.Drawing;
using System.Windows.Forms;

namespace OOPLabs.Lab4
{
    public partial class FormLab4 : Form
    {
        private MyEditor editorManager;
        private bool isMouseDown = false;

        public FormLab4()
        {
            InitializeComponent();
            DoubleBuffered = true;

            editorManager = new MyEditor();

            MouseDown += FormLab3_MouseDown;
            MouseMove += FormLab3_MouseMove;
            MouseUp += FormLab3_MouseUp;
            Paint += FormLab3_Paint;
            Load += FormLab3_Load;
            FormClosed += FormLab3_FormClosed;
        }

        private void FormLab3_Load(object sender, EventArgs e)
        {
            SelectShape(
                new PointShape(),
                "Point mode",
                pointToolStripMenuItem,
                pointToolStripMenuItem1
            );
        }

        private void FormLab3_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left && editorManager != null)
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
                editorManager?.OnLBup(e.X, e.Y, this);
            }
        }

        private void FormLab3_Paint(object sender, PaintEventArgs e)
        {
            if (editorManager == null) return;

            editorManager.OnPaint(e.Graphics);

            if (isMouseDown)
            {
                Point p = PointToClient(Cursor.Position);
                editorManager.OnMouseMove(p.X, p.Y, e.Graphics);
            }
        }

        private void FormLab3_FormClosed(object sender, FormClosedEventArgs e)
        {
            editorManager?.Dispose();
            editorManager = null;
        }

        private void UncheckAllMenu()
        {
            pointStripButton.Checked = false;
            lineStripButton.Checked = false;
            rectStripButton.Checked = false;
            ellipseStripButton.Checked = false;
            lineOOStripButton.Checked = false;
            cubeStripButton.Checked = false;

            pointToolStripMenuItem1.Checked = false;
            lineToolStripMenuItem1.Checked = false;
            rectToolStripMenuItem1.Checked = false;
            ellipseToolStripMenuItem1.Checked = false;
            lineOOToolStripMenuItem1.Checked = false;
            cubeToolStripMenuItem1.Checked = false;
        }

        private void SelectShape(
            Shape shapePrototype,
            string windowTitle,
            ToolStripButton menuItem,
            ToolStripMenuItem contextItem)
        {
            UncheckAllMenu();

            if (menuItem != null) menuItem.Checked = true;
            if (contextItem != null) contextItem.Checked = true;

            editorManager?.Start(shapePrototype);
            this.Text = windowTitle;
        }

        private void pointToolStripMenuItem_Click_1(object sender, EventArgs e)
        {
            SelectShape(new PointShape(), "Point mode", pointStripButton, pointToolStripMenuItem1);
        }

        private void lineToolStripMenuItem_Click_1(object sender, EventArgs e)
        {
            SelectShape(new LineShape(), "Line mode", lineStripButton, lineToolStripMenuItem1);
        }

        private void rectToolStripMenuItem_Click_1(object sender, EventArgs e)
        {
            SelectShape(new RectShape(), "Rectangle mode", rectStripButton, rectToolStripMenuItem1);
        }

        private void ellipseToolStripMenuItem_Click_1(object sender, EventArgs e)
        {
            SelectShape(new EllipseShape(), "Ellipse mode", ellipseStripButton, ellipseToolStripMenuItem1);
        }

        private void lineOOToolStripMenuItem_Click_1(object sender, EventArgs e)
        {
            SelectShape(new LineOOShape(), "Line with circles mode", lineOOStripButton, lineOOToolStripMenuItem1);
        }

        private void cubeToolStripMenuItem_Click_1(object sender, EventArgs e)
        {
            SelectShape(new CubeShape(), "Cube wireframe mode", cubeStripButton, cubeToolStripMenuItem1);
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