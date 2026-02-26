namespace AutoPartsPurchase
{
    partial class FormViewParts
    {
        private System.ComponentModel.IContainer components = null;
        private ListBox lstParts;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            lstParts = new ListBox();
            SuspendLayout();
            // 
            // lstParts
            // 
            lstParts.BackColor = Color.FromArgb(192, 255, 255);
            lstParts.Location = new Point(20, 20);
            lstParts.Name = "lstParts";
            lstParts.Size = new Size(470, 329);
            lstParts.TabIndex = 0;
            // 
            // FormViewParts
            // 
            BackColor = SystemColors.GradientInactiveCaption;
            ClientSize = new Size(512, 376);
            Controls.Add(lstParts);
            Name = "FormViewParts";
            Text = "Список закупок";
            ResumeLayout(false);
        }
    }
}
