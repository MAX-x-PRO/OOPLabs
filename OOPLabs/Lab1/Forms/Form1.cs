using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace OOPLabs.Lab1
{
    public partial class Form1 : Form
    {
        private string textResult = string.Empty;
        private int? numberResult = null;
        private FormModes currentMode = FormModes.none;

        public Form1()
        {
            InitializeComponent();

            Paint += Form1_Paint;
        }

        private void workToolStripMenuItem_Click(object sender, EventArgs e)
        {
            using (Work1Form dialog = new Work1Form())
            {
                if (dialog.ShowDialog() == DialogResult.OK)
                {
                    textResult = dialog.InputText;
                    currentMode = FormModes.outputText;
                    Invalidate();
                }
            }
        }

        private void work2ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            using (Work2Form dialog = new Work2Form())
            {
                if (dialog.ShowDialog() == DialogResult.OK)
                {
                    numberResult = dialog.SelectedValue;
                    currentMode = FormModes.outputNumber;
                    Invalidate();
                }
            }
        }

        private void Form1_Paint(object sender, PaintEventArgs e)
        {
            using (Font font = new Font("Arial", 16, FontStyle.Bold))
            {
                if(currentMode == FormModes.outputText && !string.IsNullOrEmpty(textResult))
                {
                    e.Graphics.DrawString($"Введений текст: {textResult}", font, Brushes.Blue, new PointF(30, 60));
                }
                else if (currentMode == FormModes.outputNumber && numberResult.HasValue)
                {
                    e.Graphics.DrawString($"Вибране число: {numberResult.Value}", font, Brushes.Red, new PointF(30, 60));
                }
            }
        }
    }
}
