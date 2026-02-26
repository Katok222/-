namespace AutoPartsPurchase
{
    partial class FormAddPart
    {
        private System.ComponentModel.IContainer components = null;
        private TextBox txtPartName;
        private TextBox txtQuantity;
        private Button btnAdd;
        private Label lblName;
        private Label lblQuantity;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            txtPartName = new TextBox();
            txtQuantity = new TextBox();
            btnAdd = new Button();
            lblName = new Label();
            lblQuantity = new Label();
            SuspendLayout();
            // 
            // txtPartName
            // 
            txtPartName.Location = new Point(290, 55);
            txtPartName.Name = "txtPartName";
            txtPartName.Size = new Size(170, 31);
            txtPartName.TabIndex = 1;
            // 
            // txtQuantity
            // 
            txtQuantity.Location = new Point(30, 55);
            txtQuantity.Name = "txtQuantity";
            txtQuantity.Size = new Size(140, 31);
            txtQuantity.TabIndex = 3;
            // 
            // btnAdd
            // 
            btnAdd.BackColor = Color.Cyan;
            btnAdd.Location = new Point(157, 135);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(143, 59);
            btnAdd.TabIndex = 4;
            btnAdd.Text = "Добавить";
            btnAdd.UseVisualStyleBackColor = false;
            btnAdd.Click += btnAdd_Click;
            // 
            // lblName
            // 
            lblName.Location = new Point(290, 19);
            lblName.Name = "lblName";
            lblName.Size = new Size(122, 33);
            lblName.TabIndex = 0;
            lblName.Text = "Название запчасти:";
            // 
            // lblQuantity
            // 
            lblQuantity.Location = new Point(30, 19);
            lblQuantity.Name = "lblQuantity";
            lblQuantity.Size = new Size(100, 23);
            lblQuantity.TabIndex = 2;
            lblQuantity.Text = "Количество:";
            // 
            // FormAddPart
            // 
            BackColor = SystemColors.GradientInactiveCaption;
            ClientSize = new Size(472, 275);
            Controls.Add(lblName);
            Controls.Add(txtPartName);
            Controls.Add(lblQuantity);
            Controls.Add(txtQuantity);
            Controls.Add(btnAdd);
            Name = "FormAddPart";
            Text = "Добавление запчасти";
            Load += FormAddPart_Load;
            ResumeLayout(false);
            PerformLayout();
        }
    }
}
