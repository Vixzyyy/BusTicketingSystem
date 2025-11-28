namespace UserInterfaceLayer.UserControls
{
    partial class CompanyCard
    {
        /// <summary> 
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary> 
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            lblCompanyName = new Label();
            lblTotalSales = new Label();
            guna2Elipse1 = new Guna.UI2.WinForms.Guna2Elipse(components);
            SuspendLayout();
            // 
            // lblCompanyName
            // 
            lblCompanyName.AutoSize = true;
            lblCompanyName.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblCompanyName.ForeColor = SystemColors.ButtonFace;
            lblCompanyName.Location = new Point(15, 14);
            lblCompanyName.Name = "lblCompanyName";
            lblCompanyName.Size = new Size(97, 25);
            lblCompanyName.TabIndex = 0;
            lblCompanyName.Text = "Company";
            // 
            // lblTotalSales
            // 
            lblTotalSales.AutoSize = true;
            lblTotalSales.Font = new Font("Segoe UI", 26.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTotalSales.ForeColor = SystemColors.ButtonFace;
            lblTotalSales.Location = new Point(12, 39);
            lblTotalSales.Name = "lblTotalSales";
            lblTotalSales.Size = new Size(100, 47);
            lblTotalSales.TabIndex = 1;
            lblTotalSales.Text = "1002";
            // 
            // guna2Elipse1
            // 
            guna2Elipse1.BorderRadius = 15;
            guna2Elipse1.TargetControl = this;
            // 
            // CompanyCard
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(214, 92, 0);
            Controls.Add(lblTotalSales);
            Controls.Add(lblCompanyName);
            Name = "CompanyCard";
            Size = new Size(204, 100);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblCompanyName;
        private Label lblTotalSales;
        private Guna.UI2.WinForms.Guna2Elipse guna2Elipse1;
    }
}
