using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SuperBattleCity
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void RightButton_Click(object sender, EventArgs e)
        {
            if (labelChoose.Text == "1 Player")
            {
                labelChoose.Text = "TestMode";
            }
            else
            {
                labelChoose.Text = "1 Player";
            }
        }

        private void LeftButton_Click(object sender, EventArgs e)
        {
            if (labelChoose.Text == "1 Player")
            {
                labelChoose.Text = "TestMode";
            }
            else
            {
                labelChoose.Text = "1 Player";
            }
        }

        private void labelChoose_Click(object sender, EventArgs e)
        {
            if (labelChoose.Text == "1 Player")
            {
                FormName option = new FormName();
                this.Hide();
                option.ShowDialog();
                Close();
            }
        }
    }
}
