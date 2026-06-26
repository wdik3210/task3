using System;
using System.Windows.Forms;

namespace helloname1
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent(); // Этот метод объявлен в Form1.Designer.cs
        }

        private void SayHelloTo(string name)
        {
            string message = $"Hello, {name}!";
            Console.WriteLine(message);
            outputBox.AppendText(message + Environment.NewLine);
        }

        private void btnTom_Click(object sender, EventArgs e)
        {
            SayHelloTo("Tom");
        }

        private void btnBob_Click(object sender, EventArgs e)
        {
            SayHelloTo("Bob");
        }

        private void btnAlice_Click(object sender, EventArgs e)
        {
            SayHelloTo("Alice");
        }
    }
}