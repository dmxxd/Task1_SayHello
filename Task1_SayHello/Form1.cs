using System;
using System.Windows.Forms;

namespace Task1_SayHello
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void SayHelloTo(string name)
        {
            MessageBox.Show($"Hello, {name}!", "Приветствие");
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