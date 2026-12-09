using System;
using System.Drawing;
using System.Windows.Forms;

namespace OOPLabs
{
    public partial class ParamsForm : Form
    {
        private TextBox txtNPoint;
        private TextBox txtXMin;
        private TextBox txtXMax;
        private TextBox txtYMin;
        private TextBox txtYMax;
        private Button btnOk;
        private Button btnCancel;

        public int[] Parameters { get; private set; }

        public ParamsForm(int[] currentParams)
        {
            Parameters = (int[])currentParams.Clone();
            InitializeUI();
        }

        private void InitializeUI()
        {
            this.Text = "Параметри";
            this.Size = new Size(310, 265);
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.StartPosition = FormStartPosition.CenterParent;

            // Допоміжна функція створення підпису та текстового поля
            TextBox AddRow(string labelText, int top, int defaultValue)
            {
                Label lbl = new Label
                {
                    Text = labelText,
                    Location = new Point(15, top + 3),
                    AutoSize = true
                };
                TextBox txt = new TextBox
                {
                    Text = defaultValue.ToString(),
                    Location = new Point(175, top),
                    Width = 100
                };
                this.Controls.Add(lbl);
                this.Controls.Add(txt);
                return txt;
            }

            txtNPoint = AddRow("Кількість точок (nPoint):", 15, Parameters[0]);
            txtXMin = AddRow("Мін. X (xMin):", 48, Parameters[1]);
            txtXMax = AddRow("Макс. X (xMax):", 81, Parameters[2]);
            txtYMin = AddRow("Мін. Y (yMin):", 114, Parameters[3]);
            txtYMax = AddRow("Макс. Y (yMax):", 147, Parameters[4]);

            btnOk = new Button
            {
                Text = "Так",
                Location = new Point(65, 185),
                Width = 80
            };
            btnOk.Click += BtnOk_Click;

            btnCancel = new Button
            {
                Text = "Відміна",
                DialogResult = DialogResult.Cancel,
                Location = new Point(160, 185),
                Width = 80
            };

            this.Controls.Add(btnOk);
            this.Controls.Add(btnCancel);
            this.AcceptButton = btnOk;
            this.CancelButton = btnCancel;
        }

        private void BtnOk_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(txtNPoint.Text, out int nPt) ||
                !int.TryParse(txtXMin.Text, out int xMin) ||
                !int.TryParse(txtXMax.Text, out int xMax) ||
                !int.TryParse(txtYMin.Text, out int yMin) ||
                !int.TryParse(txtYMax.Text, out int yMax) ||
                nPt <= 0)
            {
                MessageBox.Show("Введіть коректні цілі числа (nPoint > 0)!",
                    "Помилка вводу", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (xMin > xMax) (xMin, xMax) = (xMax, xMin);
            if (yMin > yMax) (yMin, yMax) = (yMax, yMin);

            Parameters = new int[] { nPt, xMin, xMax, yMin, yMax };
            this.DialogResult = DialogResult.OK;
            this.Close();
        }
    }
}