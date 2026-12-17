using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CalculatorAssignemnt1 
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnCalculate_Click(object sender, EventArgs e)
        {
            double num1 = Convert.ToDouble(txtFirstNumber.Text);
            double num2 = Convert.ToDouble(txtSecondNumber.Text);

            txtSum.Text = (num1 + num2).ToString();
            txtDifference.Text = (num1 - num2).ToString();
            txtProduct.Text = (num1 * num2).ToString();
        }
    }
}
