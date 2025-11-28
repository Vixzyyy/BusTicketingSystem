namespace UserInterfaceLayer.UserControls
{
    partial class TripCardControl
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
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges7 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(TripCardControl));
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges8 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges5 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges6 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            guna2Elipse1 = new Guna.UI2.WinForms.Guna2Elipse(components);
            lblBusTypeTrip = new Guna.UI2.WinForms.Guna2HtmlLabel();
            lblAvailableSeats = new Label();
            lblTripId = new Label();
            lblOriginn = new Label();
            lblDestinationn = new Label();
            lblDeparture = new Label();
            lblArrival = new Label();
            lblTravelTime = new Label();
            guna2PictureBox1 = new Guna.UI2.WinForms.Guna2PictureBox();
            lblFare = new Label();
            guna2Button1 = new Guna.UI2.WinForms.Guna2Button();
            ((System.ComponentModel.ISupportInitialize)guna2PictureBox1).BeginInit();
            SuspendLayout();
            // 
            // guna2Elipse1
            // 
            guna2Elipse1.BorderRadius = 30;
            guna2Elipse1.TargetControl = this;
            // 
            // lblBusTypeTrip
            // 
            lblBusTypeTrip.BackColor = Color.Transparent;
            lblBusTypeTrip.Font = new Font("Segoe UI Variable Display", 18F, FontStyle.Bold);
            lblBusTypeTrip.ForeColor = Color.FromArgb(26, 26, 26);
            lblBusTypeTrip.Location = new Point(32, 34);
            lblBusTypeTrip.Name = "lblBusTypeTrip";
            lblBusTypeTrip.Size = new Size(446, 42);
            lblBusTypeTrip.TabIndex = 0;
            lblBusTypeTrip.Text = "Coach - Terminal A - Terminal C";
            // 
            // lblAvailableSeats
            // 
            lblAvailableSeats.AutoSize = true;
            lblAvailableSeats.Font = new Font("Segoe UI Variable Text", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblAvailableSeats.ForeColor = Color.FromArgb(60, 60, 60);
            lblAvailableSeats.Location = new Point(32, 79);
            lblAvailableSeats.Name = "lblAvailableSeats";
            lblAvailableSeats.Size = new Size(140, 20);
            lblAvailableSeats.TabIndex = 1;
            lblAvailableSeats.Text = "(50) Available Seats";
            // 
            // lblTripId
            // 
            lblTripId.AutoSize = true;
            lblTripId.Font = new Font("Segoe UI Variable Small Semibol", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTripId.ForeColor = Color.FromArgb(26, 26, 26);
            lblTripId.Location = new Point(32, 124);
            lblTripId.Name = "lblTripId";
            lblTripId.Size = new Size(89, 22);
            lblTripId.TabIndex = 2;
            lblTripId.Text = "Trip Code";
            // 
            // lblOriginn
            // 
            lblOriginn.AutoSize = true;
            lblOriginn.Font = new Font("Segoe UI Variable Small Semibol", 13.8F, FontStyle.Bold);
            lblOriginn.ForeColor = Color.Black;
            lblOriginn.Location = new Point(296, 88);
            lblOriginn.Name = "lblOriginn";
            lblOriginn.Size = new Size(128, 31);
            lblOriginn.TabIndex = 3;
            lblOriginn.Text = "Terminal A";
            // 
            // lblDestinationn
            // 
            lblDestinationn.AutoSize = true;
            lblDestinationn.Font = new Font("Segoe UI Variable Small Semibol", 13.8F, FontStyle.Bold);
            lblDestinationn.ForeColor = Color.Black;
            lblDestinationn.Location = new Point(608, 88);
            lblDestinationn.Name = "lblDestinationn";
            lblDestinationn.Size = new Size(127, 31);
            lblDestinationn.TabIndex = 4;
            lblDestinationn.Text = "Terminal C";
            // 
            // lblDeparture
            // 
            lblDeparture.AutoSize = true;
            lblDeparture.Font = new Font("Segoe UI Variable Text", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblDeparture.ForeColor = Color.FromArgb(60, 60, 60);
            lblDeparture.Location = new Point(310, 124);
            lblDeparture.Name = "lblDeparture";
            lblDeparture.Size = new Size(46, 22);
            lblDeparture.TabIndex = 5;
            lblDeparture.Text = "8:20 ";
            // 
            // lblArrival
            // 
            lblArrival.AutoSize = true;
            lblArrival.Font = new Font("Segoe UI Variable Text", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblArrival.ForeColor = Color.FromArgb(60, 60, 60);
            lblArrival.Location = new Point(625, 126);
            lblArrival.Name = "lblArrival";
            lblArrival.Size = new Size(41, 22);
            lblArrival.TabIndex = 6;
            lblArrival.Text = "9:20";
            // 
            // lblTravelTime
            // 
            lblTravelTime.AutoSize = true;
            lblTravelTime.Font = new Font("Segoe UI Variable Text", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblTravelTime.ForeColor = Color.FromArgb(60, 60, 60);
            lblTravelTime.Location = new Point(470, 126);
            lblTravelTime.Name = "lblTravelTime";
            lblTravelTime.Size = new Size(84, 22);
            lblTravelTime.TabIndex = 7;
            lblTravelTime.Text = "03:30 min";
            // 
            // guna2PictureBox1
            // 
            guna2PictureBox1.CustomizableEdges = customizableEdges7;
            guna2PictureBox1.Image = (Image)resources.GetObject("guna2PictureBox1.Image");
            guna2PictureBox1.ImageRotate = 0F;
            guna2PictureBox1.Location = new Point(499, 95);
            guna2PictureBox1.Name = "guna2PictureBox1";
            guna2PictureBox1.ShadowDecoration.CustomizableEdges = customizableEdges8;
            guna2PictureBox1.Size = new Size(18, 28);
            guna2PictureBox1.TabIndex = 9;
            guna2PictureBox1.TabStop = false;
            // 
            // lblFare
            // 
            lblFare.AutoSize = true;
            lblFare.Font = new Font("Segoe UI Variable Small", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblFare.ForeColor = Color.FromArgb(26, 26, 26);
            lblFare.Location = new Point(875, 62);
            lblFare.Name = "lblFare";
            lblFare.Size = new Size(119, 37);
            lblFare.TabIndex = 10;
            lblFare.Text = "₱150.00";
            // 
            // guna2Button1
            // 
            guna2Button1.BackColor = Color.Transparent;
            guna2Button1.BorderColor = Color.FromArgb(214, 92, 0);
            guna2Button1.BorderRadius = 10;
            guna2Button1.BorderThickness = 1;
            guna2Button1.Cursor = Cursors.Hand;
            guna2Button1.CustomizableEdges = customizableEdges5;
            guna2Button1.DisabledState.BorderColor = Color.DarkGray;
            guna2Button1.DisabledState.CustomBorderColor = Color.DarkGray;
            guna2Button1.DisabledState.FillColor = Color.FromArgb(169, 169, 169);
            guna2Button1.DisabledState.ForeColor = Color.FromArgb(141, 141, 141);
            guna2Button1.FillColor = Color.FromArgb(232, 105, 21);
            guna2Button1.Font = new Font("Segoe UI Variable Small Semibol", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            guna2Button1.ForeColor = Color.White;
            guna2Button1.HoverState.FillColor = Color.FromArgb(244, 124, 35);
            guna2Button1.HoverState.Font = new Font("Segoe UI Variable Small Semibol", 10.8F, FontStyle.Bold);
            guna2Button1.HoverState.ForeColor = Color.White;
            guna2Button1.Location = new Point(844, 111);
            guna2Button1.Name = "guna2Button1";
            guna2Button1.PressedColor = Color.FromArgb(201, 85, 0);
            guna2Button1.PressedDepth = 0;
            guna2Button1.ShadowDecoration.BorderRadius = 10;
            guna2Button1.ShadowDecoration.Color = Color.FromArgb(0, 0, 0, 2);
            guna2Button1.ShadowDecoration.CustomizableEdges = customizableEdges6;
            guna2Button1.ShadowDecoration.Depth = 5;
            guna2Button1.ShadowDecoration.Enabled = true;
            guna2Button1.Size = new Size(181, 36);
            guna2Button1.TabIndex = 10106;
            guna2Button1.Text = "Select Seats";
            guna2Button1.Click += guna2Button1_Click;
            // 
            // TripCardControl
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(248, 243, 238);
            Controls.Add(guna2Button1);
            Controls.Add(lblFare);
            Controls.Add(guna2PictureBox1);
            Controls.Add(lblTravelTime);
            Controls.Add(lblArrival);
            Controls.Add(lblDeparture);
            Controls.Add(lblDestinationn);
            Controls.Add(lblOriginn);
            Controls.Add(lblTripId);
            Controls.Add(lblAvailableSeats);
            Controls.Add(lblBusTypeTrip);
            Margin = new Padding(21, 20, 21, 20);
            Name = "TripCardControl";
            Size = new Size(1058, 197);
            Load += TripCardControl_Load;
            ((System.ComponentModel.ISupportInitialize)guna2PictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Guna.UI2.WinForms.Guna2Elipse guna2Elipse1;
        private Label lblAvailableSeats;
        private Guna.UI2.WinForms.Guna2HtmlLabel lblBusTypeTrip;
        private Label lblTripId;
        private Label lblDeparture;
        private Label lblDestinationn;
        private Label lblOriginn;
        private Label lblArrival;
        private Label lblFare;
        private Guna.UI2.WinForms.Guna2PictureBox guna2PictureBox1;
        private Label lblTravelTime;
        private Guna.UI2.WinForms.Guna2Button guna2Button1;
    }
}
