namespace UserInterfaceLayer
{
    partial class KioskBaseForm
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
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges1 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges2 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(KioskBaseForm));
            timer1 = new System.Windows.Forms.Timer(components);
            guna2GradientPanel1 = new Guna.UI2.WinForms.Guna2GradientPanel();
            lblTime = new Label();
            lblDateTime = new Label();
            label1 = new Label();
            pictureBox1 = new PictureBox();
            panel4 = new Guna.UI2.WinForms.Guna2ShadowPanel();
            elipse = new Guna.UI2.WinForms.Guna2Elipse(components);
            guna2GradientPanel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // timer1
            // 
            timer1.Enabled = true;
            timer1.Interval = 1000;
            timer1.Tick += timer1_Tick;
            // 
            // guna2GradientPanel1
            // 
            guna2GradientPanel1.BackColor = Color.Transparent;
            guna2GradientPanel1.Controls.Add(lblTime);
            guna2GradientPanel1.Controls.Add(lblDateTime);
            guna2GradientPanel1.Controls.Add(label1);
            guna2GradientPanel1.Controls.Add(pictureBox1);
            guna2GradientPanel1.Controls.Add(panel4);
            guna2GradientPanel1.CustomizableEdges = customizableEdges1;
            guna2GradientPanel1.FillColor = Color.FromArgb(197, 85, 15);
            guna2GradientPanel1.FillColor2 = Color.FromArgb(197, 85, 15);
            guna2GradientPanel1.Location = new Point(-1, 0);
            guna2GradientPanel1.Margin = new Padding(3, 4, 3, 4);
            guna2GradientPanel1.Name = "guna2GradientPanel1";
            guna2GradientPanel1.ShadowDecoration.CustomizableEdges = customizableEdges2;
            guna2GradientPanel1.Size = new Size(1587, 968);
            guna2GradientPanel1.TabIndex = 2;
            guna2GradientPanel1.UseTransparentBackground = true;
            guna2GradientPanel1.Paint += guna2GradientPanel1_Paint;
            // 
            // lblTime
            // 
            lblTime.AutoSize = true;
            lblTime.Font = new Font("Segoe UI Variable Display", 16F, FontStyle.Bold);
            lblTime.ForeColor = Color.White;
            lblTime.Location = new Point(45, 95);
            lblTime.Name = "lblTime";
            lblTime.Size = new Size(22, 36);
            lblTime.TabIndex = 19;
            lblTime.Text = ".";
            // 
            // lblDateTime
            // 
            lblDateTime.AutoSize = true;
            lblDateTime.Font = new Font("Segoe UI Variable Small", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblDateTime.ForeColor = Color.White;
            lblDateTime.Location = new Point(35, 128);
            lblDateTime.Name = "lblDateTime";
            lblDateTime.Size = new Size(12, 20);
            lblDateTime.TabIndex = 18;
            lblDateTime.Text = ".";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Cursor = Cursors.Hand;
            label1.Font = new Font("Segoe UI Variable Display", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.White;
            label1.Location = new Point(45, 900);
            label1.Name = "label1";
            label1.Size = new Size(58, 24);
            label1.TabIndex = 5;
            label1.Text = "Home";
            label1.Click += label1_Click;
            // 
            // pictureBox1
            // 
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new Point(30, 13);
            pictureBox1.Margin = new Padding(3, 4, 3, 4);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(145, 88);
            pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox1.TabIndex = 1;
            pictureBox1.TabStop = false;
            pictureBox1.Click += pictureBox1_Click;
            // 
            // panel4
            // 
            panel4.BackColor = Color.Transparent;
            panel4.FillColor = Color.White;
            panel4.Location = new Point(207, 13);
            panel4.Margin = new Padding(3, 4, 3, 4);
            panel4.Name = "panel4";
            panel4.Radius = 10;
            panel4.ShadowColor = Color.Black;
            panel4.ShadowDepth = 200;
            panel4.Size = new Size(1345, 941);
            panel4.TabIndex = 0;
            panel4.Paint += panel4_Paint;
            // 
            // elipse
            // 
            elipse.BorderRadius = 20;
            elipse.TargetControl = this;
            // 
            // KioskBaseForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(1568, 956);
            Controls.Add(guna2GradientPanel1);
            FormBorderStyle = FormBorderStyle.None;
            Margin = new Padding(3, 4, 3, 4);
            Name = "KioskBaseForm";
            StartPosition = FormStartPosition.CenterScreen;
            Load += KioskBaseForm_Load;
            guna2GradientPanel1.ResumeLayout(false);
            guna2GradientPanel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.Timer timer1;
        private Guna.UI2.WinForms.Guna2GradientPanel guna2GradientPanel1;
        private PictureBox pictureBox1;
        private Guna.UI2.WinForms.Guna2ShadowPanel panel4;
        private Label label1;
        private Guna.UI2.WinForms.Guna2Elipse elipse;
        private Label lblTime;
        private Label lblDateTime;
    }
}