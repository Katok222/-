namespace AutoPartsPurchase
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;
        private Button btnAddPart;
        private Button btnViewParts;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            btnAddPart = new Button();
            btnViewParts = new Button();
            SuspendLayout();
            // 
            // btnAddPart
            // 
            btnAddPart.BackColor = Color.Cyan;
            btnAddPart.Location = new Point(468, 157);
            btnAddPart.Name = "btnAddPart";
            btnAddPart.Size = new Size(255, 82);
            btnAddPart.TabIndex = 0;
            btnAddPart.Text = "Добавить запчасть";
            btnAddPart.UseVisualStyleBackColor = false;
            btnAddPart.Click += btnAddPart_Click;
            // 
            // btnViewParts
            // 
            btnViewParts.BackColor = Color.Cyan;
            btnViewParts.Location = new Point(48, 157);
            btnViewParts.Name = "btnViewParts";
            btnViewParts.Size = new Size(255, 82);
            btnViewParts.TabIndex = 1;
            btnViewParts.Text = "Просмотреть закупки";
            btnViewParts.UseVisualStyleBackColor = false;
            btnViewParts.Click += btnViewParts_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.GradientInactiveCaption;
            ClientSize = new Size(800, 450);
            Controls.Add(btnAddPart);
            Controls.Add(btnViewParts);
            Name = "Form1";
            Text = "Главная форма";
            Load += Form1_Load;
            ResumeLayout(false);
        }

        #endregion
    }
}
