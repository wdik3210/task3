using System;
using System.Windows.Forms;

namespace calcold
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void CalculateAge(int birthYear, int currentYear)
        {
            int age = currentYear - birthYear;
            string message = $"Возраст: {age} лет";
            Console.WriteLine(message);
            lblResult.Text += message + Environment.NewLine;
        }

        private void btnCalculate_Click(object sender, EventArgs e)
        {
            lblResult.Text = "Результат:\n";
            CalculateAge(1990, 2024);
            CalculateAge(2005, 2024);
        }
    }
}