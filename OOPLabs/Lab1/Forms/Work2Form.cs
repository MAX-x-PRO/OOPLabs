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
    public partial class Work2Form : Form
    {
        public int SelectedValue => trackBar1.Value;

        public Work2Form()
        {
            InitializeComponent();

            trackBar1.Minimum = 1;
            trackBar1.Maximum = 100;
            trackBar1.Value = 1;

            btnOk.DialogResult = DialogResult.OK;
            btnCancel.DialogResult = DialogResult.Cancel;

            trackBar1.ValueChanged += trackBar1_ValueChanged;
            label1.Text = trackBar1.Value.ToString();
        }

        private void trackBar1_ValueChanged(object sender, EventArgs e)
        {
            label1.Text = trackBar1.Value.ToString();
        }
    }
}
