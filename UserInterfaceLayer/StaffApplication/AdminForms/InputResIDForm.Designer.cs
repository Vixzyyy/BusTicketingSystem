namespace UserInterfaceLayer.KioskApplication.Forms
{
    partial class InputResIDForm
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

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges3 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges4 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges1 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges2 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            pnlCheckRes = new Panel();
            guna2ShadowPanel4 = new Guna.UI2.WinForms.Guna2ShadowPanel();
            label2 = new Label();
            btnConfirm = new Guna.UI2.WinForms.Guna2Button();
            elipse = new Guna.UI2.WinForms.Guna2Elipse(components);
            guna2TextBox1 = new Guna.UI2.WinForms.Guna2TextBox();
            pnlCheckRes.SuspendLayout();
            guna2ShadowPanel4.SuspendLayout();
            SuspendLayout();
            // 
            // pnlCheckRes
            // 
            pnlCheckRes.BackColor = Color.White;
            pnlCheckRes.Controls.Add(guna2ShadowPanel4);
            pnlCheckRes.Location = new Point(0, 0);
            pnlCheckRes.Name = "pnlCheckRes";
            pnlCheckRes.Size = new Size(1078, 591);
            pnlCheckRes.TabIndex = 10026;
            pnlCheckRes.Paint += pnlCheckRes_Paint;
            // 
            // guna2ShadowPanel4
            // 
            guna2ShadowPanel4.BackColor = Color.Transparent;
            guna2ShadowPanel4.Controls.Add(guna2TextBox1);
            guna2ShadowPanel4.Controls.Add(label2);
            guna2ShadowPanel4.Controls.Add(btnConfirm);
            guna2ShadowPanel4.FillColor = Color.FromArgb(248, 243, 238);
            guna2ShadowPanel4.Location = new Point(116, 183);
            guna2ShadowPanel4.Margin = new Padding(3, 2, 3, 2);
            guna2ShadowPanel4.Name = "guna2ShadowPanel4";
            guna2ShadowPanel4.Radius = 10;
            guna2ShadowPanel4.ShadowColor = Color.FromArgb(80, 80, 80);
            guna2ShadowPanel4.ShadowDepth = 80;
            guna2ShadowPanel4.Size = new Size(838, 136);
            guna2ShadowPanel4.TabIndex = 10017;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI Variable Small", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label2.ForeColor = Color.FromArgb(26, 26, 26);
            label2.Location = new Point(79, 36);
            label2.Name = "label2";
            label2.Size = new Size(157, 21);
            label2.TabIndex = 10114;
            label2.Text = "Input Reservation ID";
            // 
            // btnConfirm
            // 
            btnConfirm.BackColor = Color.Transparent;
            btnConfirm.BorderColor = Color.FromArgb(214, 92, 0);
            btnConfirm.BorderRadius = 10;
            btnConfirm.BorderThickness = 1;
            btnConfirm.Cursor = Cursors.Hand;
            btnConfirm.CustomizableEdges = customizableEdges3;
            btnConfirm.DisabledState.BorderColor = Color.DarkGray;
            btnConfirm.DisabledState.CustomBorderColor = Color.DarkGray;
            btnConfirm.DisabledState.FillColor = Color.FromArgb(169, 169, 169);
            btnConfirm.DisabledState.ForeColor = Color.FromArgb(141, 141, 141);
            btnConfirm.FillColor = Color.FromArgb(232, 105, 21);
            btnConfirm.Font = new Font("Segoe UI Variable Small Semibol", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnConfirm.ForeColor = Color.White;
            btnConfirm.HoverState.FillColor = Color.FromArgb(244, 124, 35);
            btnConfirm.HoverState.Font = new Font("Segoe UI Variable Small Semibol", 10.8F, FontStyle.Bold);
            btnConfirm.HoverState.ForeColor = Color.White;
            btnConfirm.Location = new Point(415, 78);
            btnConfirm.Margin = new Padding(3, 2, 3, 2);
            btnConfirm.Name = "btnConfirm";
            btnConfirm.PressedColor = Color.FromArgb(201, 85, 0);
            btnConfirm.PressedDepth = 0;
            btnConfirm.ShadowDecoration.BorderRadius = 10;
            btnConfirm.ShadowDecoration.Color = Color.FromArgb(0, 0, 0, 2);
            btnConfirm.ShadowDecoration.CustomizableEdges = customizableEdges4;
            btnConfirm.ShadowDecoration.Depth = 5;
            btnConfirm.ShadowDecoration.Enabled = true;
            btnConfirm.Size = new Size(158, 36);
            btnConfirm.TabIndex = 10112;
            btnConfirm.Text = "Confirm";
            btnConfirm.Click += btnConfirm_Click_1;
            // 
            // elipse
            // 
            elipse.BorderRadius = 50;
            elipse.TargetControl = this;
            // 
            // guna2TextBox1
            // 
            guna2TextBox1.BorderRadius = 10;
            guna2TextBox1.CustomizableEdges = customizableEdges1;
            guna2TextBox1.DefaultText = "";
            guna2TextBox1.DisabledState.BorderColor = Color.FromArgb(208, 208, 208);
            guna2TextBox1.DisabledState.FillColor = Color.FromArgb(226, 226, 226);
            guna2TextBox1.DisabledState.ForeColor = Color.FromArgb(138, 138, 138);
            guna2TextBox1.DisabledState.PlaceholderForeColor = Color.FromArgb(138, 138, 138);
            guna2TextBox1.FocusedState.BorderColor = Color.FromArgb(94, 148, 255);
            guna2TextBox1.Font = new Font("Segoe UI", 9F);
            guna2TextBox1.HoverState.BorderColor = Color.FromArgb(94, 148, 255);
            guna2TextBox1.Location = new Point(279, 26);
            guna2TextBox1.Name = "guna2TextBox1";
            guna2TextBox1.PlaceholderText = "";
            guna2TextBox1.SelectedText = "";
            guna2TextBox1.ShadowDecoration.CustomizableEdges = customizableEdges2;
            guna2TextBox1.Size = new Size(351, 36);
            guna2TextBox1.TabIndex = 10115;
            // 
            // InputResIDForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(1078, 591);
            Controls.Add(pnlCheckRes);
            FormBorderStyle = FormBorderStyle.None;
            Margin = new Padding(3, 2, 3, 2);
            Name = "InputResIDForm";
            Text = "InputResIDForm";
            Load += InputResIDForm_Load;
            pnlCheckRes.ResumeLayout(false);
            guna2ShadowPanel4.ResumeLayout(false);
            guna2ShadowPanel4.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        public Panel pnlCheckRes;
        public Guna.UI2.WinForms.Guna2Elipse elipse;
        public Guna.UI2.WinForms.Guna2ShadowPanel guna2ShadowPanel4;
        public Label label2;
        public Guna.UI2.WinForms.Guna2Button btnConfirm;
        public Guna.UI2.WinForms.Guna2TextBox guna2TextBox1;
    }
}