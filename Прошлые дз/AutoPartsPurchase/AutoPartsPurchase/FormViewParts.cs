using System;
using System.Windows.Forms;

namespace AutoPartsPurchase
{
    public partial class FormViewParts : Form
    {
        public FormViewParts()
        {
            InitializeComponent();
            UpdateList();
        }

        private void UpdateList()
        {
            lstParts.Items.Clear();
            foreach (var part in Program.partsList)
            {
                lstParts.Items.Add(part);
            }
        }
    }
}

