using System;
using System.Windows.Forms;

namespace AutoPartsPurchase
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            // Можно оставить пустым
        }

        private void btnAddPart_Click(object sender, EventArgs e)
        {
            FormAddPart addForm = new FormAddPart();
            addForm.Show();
        }

        private void btnViewParts_Click(object sender, EventArgs e)
        {
            FormViewParts viewForm = new FormViewParts();
            viewForm.Show();
        }
    }
}
