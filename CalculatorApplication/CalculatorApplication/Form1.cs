using System;
using System.Windows.Forms;

namespace CalculatorApplication
{
    public partial class Form1 : Form
    {
        CalculatorClass cal;
        public Form1()
        {
            InitializeComponent();

            cal = new CalculatorClass();
            cbOperator.Items.AddRange(new string[] { "+", "-", "*", "/" });
        }

        private void button1_Click(object sender, EventArgs e)
        {
            double num1 = Convert.ToDouble(txtBoxInput1.Text);
            double num2 = Convert.ToDouble(txtBoxInput2.Text);
            string op = cbOperator.SelectedItem?.ToString();

            double result = 0;

            switch (op)
            {
                case "+":
                    cal.CalculateEvent += new Formula<double>(cal.GetSum);
                    result = cal.GetSum(num1, num2);
                    cal.CalculateEvent -= new Formula<double>(cal.GetSum);
                    break;
                case "-":
                    cal.CalculateEvent += new Formula<double>(cal.GetDifference);
                    result = cal.GetDifference(num1, num2);
                    cal.CalculateEvent -= new Formula<double>(cal.GetDifference);
                    break;
                case "*":
                    cal.CalculateEvent += new Formula<double>(cal.GetProduct);
                    result = cal.GetProduct(num1, num2);
                    cal.CalculateEvent -= new Formula<double>(cal.GetProduct);
                    break;
                case "/":
                    cal.CalculateEvent += new Formula<double>(cal.GetQuotient);
                    result = cal.GetQuotient(num1, num2);
                    cal.CalculateEvent -= new Formula<double>(cal.GetQuotient);
                    break;
                default:
                    MessageBox.Show("Please select a valid operator.");
                    return;
            }

            lblDisplayTotal.Text = result.ToString();
        }
    }
}
