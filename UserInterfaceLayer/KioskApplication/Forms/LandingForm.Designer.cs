namespace UserInterfaceLayer.KioskApplication.Forms
{
    partial class LandingForm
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
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges5 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges6 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(LandingForm));
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges7 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges8 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            elipse = new Guna.UI2.WinForms.Guna2Elipse(components);
            guna2GradientPanel1 = new Guna.UI2.WinForms.Guna2GradientPanel();
            lblDateTime = new Label();
            pictureBox1 = new PictureBox();
            panel1 = new Guna.UI2.WinForms.Guna2ShadowPanel();
            btnReserveTrip = new Guna.UI2.WinForms.Guna2Button();
            label5 = new Label();
            guna2Separator1 = new Guna.UI2.WinForms.Guna2Separator();
            label4 = new Label();
            label2 = new Label();
            timer1 = new System.Windows.Forms.Timer(components);
            guna2GradientPanel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // elipse
            // 
            elipse.BorderRadius = 20;
            elipse.TargetControl = this;
            // 
            // guna2GradientPanel1
            // 
            guna2GradientPanel1.BackColor = Color.Transparent;
            guna2GradientPanel1.Controls.Add(lblDateTime);
            guna2GradientPanel1.Controls.Add(pictureBox1);
            guna2GradientPanel1.Controls.Add(panel1);
            guna2GradientPanel1.CustomizableEdges = customizableEdges5;
            guna2GradientPanel1.FillColor = Color.FromArgb(197, 85, 15);
            guna2GradientPanel1.FillColor2 = Color.FromArgb(197, 85, 15);
            guna2GradientPanel1.Location = new Point(0, 0);
            guna2GradientPanel1.Name = "guna2GradientPanel1";
            guna2GradientPanel1.ShadowDecoration.CustomizableEdges = customizableEdges6;
            guna2GradientPanel1.Size = new Size(1365, 747);
            guna2GradientPanel1.TabIndex = 1;
            guna2GradientPanel1.UseTransparentBackground = true;
            guna2GradientPanel1.Paint += guna2GradientPanel1_Paint;
            // 
            // lblDateTime
            // 
            lblDateTime.AutoSize = true;
            lblDateTime.Font = new Font("Segoe UI Variable Display", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblDateTime.ForeColor = Color.White;
            lblDateTime.Location = new Point(1037, 14);
            lblDateTime.Name = "lblDateTime";
            lblDateTime.Size = new Size(14, 21);
            lblDateTime.TabIndex = 3;
            lblDateTime.Text = ".";
            lblDateTime.Click += lblDateTime_Click;
            // 
            // pictureBox1
            // 
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new Point(16, 22);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(88, 46);
            pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox1.TabIndex = 1;
            pictureBox1.TabStop = false;
            // 
            // panel1
            // 
            panel1.BackColor = Color.Transparent;
            panel1.Controls.Add(btnReserveTrip);
            panel1.Controls.Add(label5);
            panel1.Controls.Add(guna2Separator1);
            panel1.Controls.Add(label4);
            panel1.Controls.Add(label2);
            panel1.FillColor = Color.FromArgb(248, 243, 238);
            panel1.Location = new Point(115, 44);
            panel1.Name = "panel1";
            panel1.Radius = 10;
            panel1.ShadowColor = Color.Black;
            panel1.ShadowDepth = 200;
            panel1.Size = new Size(1242, 697);
            panel1.TabIndex = 0;
            // 
            // btnReserveTrip
            // 
            btnReserveTrip.BackColor = Color.Transparent;
            btnReserveTrip.BorderColor = Color.FromArgb(214, 92, 0);
            btnReserveTrip.BorderRadius = 10;
            btnReserveTrip.BorderThickness = 1;
            btnReserveTrip.Cursor = Cursors.Hand;
            btnReserveTrip.CustomizableEdges = customizableEdges7;
            btnReserveTrip.DisabledState.BorderColor = Color.DarkGray;
            btnReserveTrip.DisabledState.CustomBorderColor = Color.DarkGray;
            btnReserveTrip.DisabledState.FillColor = Color.FromArgb(169, 169, 169);
            btnReserveTrip.DisabledState.ForeColor = Color.FromArgb(141, 141, 141);
            btnReserveTrip.FillColor = Color.FromArgb(232, 105, 21);
            btnReserveTrip.Font = new Font("Segoe UI Variable Display", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnReserveTrip.ForeColor = Color.White;
            btnReserveTrip.HoverState.FillColor = Color.FromArgb(244, 124, 35);
            btnReserveTrip.HoverState.Font = new Font("Segoe UI Variable Display", 18F, FontStyle.Bold);
            btnReserveTrip.HoverState.ForeColor = Color.White;
            btnReserveTrip.Location = new Point(439, 414);
            btnReserveTrip.Margin = new Padding(3, 2, 3, 2);
            btnReserveTrip.Name = "btnReserveTrip";
            btnReserveTrip.PressedColor = Color.FromArgb(201, 85, 0);
            btnReserveTrip.PressedDepth = 0;
            btnReserveTrip.ShadowDecoration.BorderRadius = 10;
            btnReserveTrip.ShadowDecoration.Color = Color.FromArgb(0, 0, 0, 2);
            btnReserveTrip.ShadowDecoration.CustomizableEdges = customizableEdges8;
            btnReserveTrip.ShadowDecoration.Depth = 5;
            btnReserveTrip.Size = new Size(354, 69);
            btnReserveTrip.TabIndex = 8;
            btnReserveTrip.Text = "Create Reservation";
            btnReserveTrip.Click += guna2Button1_Click;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI Variable Display", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label5.ForeColor = Color.FromArgb(108, 108, 108);
            label5.Location = new Point(357, 513);
            label5.Name = "label5";
            label5.Size = new Size(515, 60);
            label5.TabIndex = 7;
            label5.Text = resources.GetString("label5.Text");
            label5.TextAlign = ContentAlignment.MiddleCenter;
            label5.Click += label5_Click;
            // 
            // guna2Separator1
            // 
            guna2Separator1.FillColor = Color.FromArgb(197, 85, 15);
            guna2Separator1.FillThickness = 3;
            guna2Separator1.Location = new Point(179, 278);
            guna2Separator1.Name = "guna2Separator1";
            guna2Separator1.Size = new Size(502, 9);
            guna2Separator1.TabIndex = 3;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Lucida Fax", 28.2F, FontStyle.Italic, GraphicsUnit.Point, 0);
            label4.ForeColor = Color.FromArgb(60, 60, 60);
            label4.Location = new Point(170, 290);
            label4.Name = "label4";
            label4.Size = new Size(475, 43);
            label4.TabIndex = 2;
            label4.Text = "One Ride, Like No Other";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Tahoma", 85F, FontStyle.Bold);
            label2.ForeColor = Color.FromArgb(26, 26, 26);
            label2.Location = new Point(147, 158);
            label2.Name = "label2";
            label2.Size = new Size(871, 138);
            label2.TabIndex = 0;
            label2.Text = "UNO EXPRESS";
            // 
            // timer1
            // 
            timer1.Enabled = true;
            timer1.Tick += timer1_Tick;
            // 
            // LandingForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(1213, 591);
            Controls.Add(guna2GradientPanel1);
            FormBorderStyle = FormBorderStyle.None;
            Name = "LandingForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "LandingForm";
            Load += LandingForm_Load;
            guna2GradientPanel1.ResumeLayout(false);
            guna2GradientPanel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ResumeLayout(false);

        }

        #endregion

        private Guna.UI2.WinForms.Guna2Elipse elipse;
        private Guna.UI2.WinForms.Guna2GradientPanel guna2GradientPanel1;
        private Guna.UI2.WinForms.Guna2ShadowPanel panel1;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label2;
        private Guna.UI2.WinForms.Guna2Separator guna2Separator1;
        private System.Windows.Forms.Label label5;
        private Label lblDateTime;
        private System.Windows.Forms.Timer timer1;
        private Guna.UI2.WinForms.Guna2Button btnReserveTrip;
    }
}