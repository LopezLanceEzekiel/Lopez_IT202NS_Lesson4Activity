using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Lesson4
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void BPRateHr_textBox_TextChanged(object sender, EventArgs e)
        {
            double rate;
            double otherIncomeRate;

            if (string.IsNullOrWhiteSpace(BPRateHr_textBox.Text))
            {
                MessageBox.Show("Basic Pay Rate is required.");
                BPRateHr_textBox.Focus();
            }
            else if (double.TryParse(BPRateHr_textBox.Text, out rate) == false)
            {
                MessageBox.Show("Basic Pay Rate must be a number.");
                BPRateHr_textBox.Clear();
                BPRateHr_textBox.Focus();
            }
            else if (string.IsNullOrWhiteSpace(OTHINCRateHr_textBox.Text))
            {
                MessageBox.Show("Other Income Rate is required.");
                OTHINCRateHr_textBox.Focus();
            }
            else if (double.TryParse(OTHINCRateHr_textBox.Text, out otherIncomeRate) == false)
            {
                MessageBox.Show("Other Income Rate must be a number.");
                OTHINCRateHr_textBox.Clear();
                OTHINCRateHr_textBox.Focus();
            }
            else
            {
                double gross = rate + otherIncomeRate;
                GROSSINCOME_textBox.Text = gross.ToString("F2");
            }
        }
    }
}
