using OOPLabs.Lab5.Shapes;
using System;
using System.Drawing;
using System.Windows.Forms;

namespace OOPLabs.Lab5
{
    public partial class FormLab5 : Form
    {
        private MyEditor editorManager;
        private MyTableForm tableForm;
        private bool isMouseDown = false;

        public FormLab5()
        {
            InitializeComponent();
            DoubleBuffered = true;

            editorManager = MyEditor.GetInstance();
            RegisterAllShapePrototypes();

            tableForm = new MyTableForm();
            tableForm.RowSelected += TableForm_RowSelected;
            tableForm.RowDeleted += TableForm_RowDeleted;
            tableForm.VisibilityChanged += TableForm_VisibilityChanged;
            tableForm.ClearRequested += TableForm_ClearRequested;

            editorManager.ShapeAdded += EditorManager_ShapeAdded;
            editorManager.ShapesCleared += EditorManager_ShapesCleared;
            editorManager.ShapeRemoved += EditorManager_ShapeRemoved;

            MouseDown += FormLab3_MouseDown;
            MouseMove += FormLab3_MouseMove;
            MouseUp += FormLab3_MouseUp;
            Paint += FormLab3_Paint;
            Load += FormLab3_Load;
            FormClosed += FormLab3_FormClosed;
        }

        private void RegisterAllShapePrototypes()
        {
            editorManager.RegisterPrototype(new PointShape());
            editorManager.RegisterPrototype(new LineShape());
            editorManager.RegisterPrototype(new RectShape());
            editorManager.RegisterPrototype(new EllipseShape());
            editorManager.RegisterPrototype(new LineOOShape());
            editorManager.RegisterPrototype(new CubeShape());
        }

        private void FormLab3_Load(object sender, EventArgs e)
        {
            SelectShape(
                new PointShape(),
                "Point mode",
                pointStripButton,
                pointToolStripMenuItem1
            );
        }

        // --- Editor -> table ---
        private void EditorManager_ShapeAdded(Shape shape)
        {
            tableForm?.AddRow(shape.ShapeName, shape.X1, shape.Y1, shape.X2, shape.Y2);
        }

        private void EditorManager_ShapesCleared()
        {
            tableForm?.ClearTable();
        }

        private void EditorManager_ShapeRemoved(int index)
        {
            tableForm?.RemoveRow(index);
        }

        // --- Table -> editor ---
        private void TableForm_RowSelected(int index)
        {
            editorManager?.SelectShapeAt(index);
            Invalidate();
        }

        private void TableForm_RowDeleted(int index)
        {
            editorManager?.RemoveShapeAt(index);
            Invalidate();
        }

        private void TableForm_VisibilityChanged(bool isVisible)
        {
            if (tableToolStripMenuItem != null) tableToolStripMenuItem.Checked = isVisible;
            if (tableStripButton != null) tableStripButton.Checked = isVisible;
        }

        private void ClearAll()
        {
            isMouseDown = false;
            editorManager?.Clear();
            Invalidate();
        }

        private void TableForm_ClearRequested()
        {
            ClearAll();
        }

        private void clearToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ClearAll();
        }

        // --- Mouse and paint ---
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
            MyEditor.DestroyInstance();
            editorManager = null;
        }

        // --- Open / close table window ---
        private void tableToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (tableForm.Visible)
            {
                tableForm.Hide();
                TableForm_VisibilityChanged(false);
            }
            else
            {
                tableForm.Show(this);
                TableForm_VisibilityChanged(true);
            }
        }

        // --- Save and load ---
        private void saveToolStripMenuItem_Click(object sender, EventArgs e)
        {
            using (SaveFileDialog sfd = new SaveFileDialog())
            {
                sfd.Filter = "Текстові файли (*.txt)|*.txt|Усі файли (*.*)|*.*";
                sfd.Title = "Зберегти фігури у файл";
                if (sfd.ShowDialog(this) == DialogResult.OK)
                {
                    editorManager?.SaveToFile(sfd.FileName);
                }
            }
        }

        private void openToolStripMenuItem_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog ofd = new OpenFileDialog())
            {
                ofd.Filter = "Текстові файли (*.txt)|*.txt|Усі файли (*.*)|*.*";
                ofd.Title = "Завантажити фігури з файлу";
                if (ofd.ShowDialog(this) == DialogResult.OK)
                {
                    editorManager?.LoadFromFile(ofd.FileName);
                    Invalidate();
                }
            }
        }

        // --- Switch shape type ---
        private void UncheckAllMenu()
        {
            pointToolStripMenuItem1.Checked = false;
            lineToolStripMenuItem1.Checked = false;
            rectToolStripMenuItem1.Checked = false;
            ellipseToolStripMenuItem1.Checked = false;
            lineOOToolStripMenuItem1.Checked = false;
            cubeToolStripMenuItem1.Checked = false;

            pointStripButton.Checked = false;
            lineStripButton.Checked = false;
            rectStripButton.Checked = false;
            ellipseStripButton.Checked = false;
            lineOOStripButton.Checked = false;
            cubeStripButton.Checked = false;
        }

        private void SelectShape(
            Shape shapePrototype,
            string windowTitle,
            ToolStripButton toolbarItem,
            ToolStripMenuItem menuItem)
        {
            UncheckAllMenu();

            if (toolbarItem != null) toolbarItem.Checked = true;
            if (menuItem != null) menuItem.Checked = true;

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