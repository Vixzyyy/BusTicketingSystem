namespace UserInterfaceLayer.StaffApplication.Forms
{
    partial class ReportsForm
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
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges11 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges12 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges9 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges10 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges7 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges8 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            guna2Elipse1 = new Guna.UI2.WinForms.Guna2Elipse(components);
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            dtpFrom = new Guna.UI2.WinForms.Guna2DateTimePicker();
            dtpTo = new Guna.UI2.WinForms.Guna2DateTimePicker();
            guna2Separator2 = new Guna.UI2.WinForms.Guna2Separator();
            btnGenerate = new Guna.UI2.WinForms.Guna2Button();
            cbTripSummary = new Guna.UI2.WinForms.Guna2CheckBox();
            cbReservationReport = new Guna.UI2.WinForms.Guna2CheckBox();
            cbRevenueReport = new Guna.UI2.WinForms.Guna2CheckBox();
            cbBusPerformance = new Guna.UI2.WinForms.Guna2CheckBox();
            label4 = new Label();
            guna2Separator3 = new Guna.UI2.WinForms.Guna2Separator();
            label5 = new Label();
            label6 = new Label();
            label7 = new Label();
            lblTotalReservations = new Label();
            lblTotalTrips = new Label();
            lblTotalRevenue = new Label();
            SuspendLayout();
            // 
            // guna2Elipse1
            // 
            guna2Elipse1.BorderRadius = 50;
            guna2Elipse1.TargetControl = this;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Lucida Fax", 29F, FontStyle.Bold);
            label1.ForeColor = Color.FromArgb(128, 64, 0);
            label1.Location = new Point(33, 31);
            label1.Margin = new Padding(4, 0, 4, 0);
            label1.Name = "label1";
            label1.Size = new Size(417, 44);
            label1.TabIndex = 10124;
            label1.Text = "Reports Dashboard";
            label1.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 12F);
            label2.ForeColor = Color.FromArgb(128, 64, 0);
            label2.Location = new Point(55, 134);
            label2.Margin = new Padding(4, 0, 4, 0);
            label2.Name = "label2";
            label2.Size = new Size(50, 21);
            label2.TabIndex = 10125;
            label2.Text = "From:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 12F);
            label3.ForeColor = Color.FromArgb(128, 64, 0);
            label3.Location = new Point(472, 134);
            label3.Margin = new Padding(4, 0, 4, 0);
            label3.Name = "label3";
            label3.Size = new Size(28, 21);
            label3.TabIndex = 10127;
            label3.Text = "To:";
            // 
            // dtpFrom
            // 
            dtpFrom.Animated = true;
            dtpFrom.AutoRoundedCorners = true;
            dtpFrom.BackColor = Color.Transparent;
            dtpFrom.BorderRadius = 12;
            dtpFrom.Checked = true;
            dtpFrom.CustomizableEdges = customizableEdges11;
            dtpFrom.FillColor = SystemColors.ButtonHighlight;
            dtpFrom.FocusedColor = Color.Linen;
            dtpFrom.Font = new Font("Segoe UI", 12F);
            dtpFrom.Format = DateTimePickerFormat.Long;
            dtpFrom.Location = new Point(126, 131);
            dtpFrom.Margin = new Padding(4);
            dtpFrom.MaxDate = new DateTime(9998, 12, 31, 0, 0, 0, 0);
            dtpFrom.MinDate = new DateTime(2000, 1, 1, 0, 0, 0, 0);
            dtpFrom.Name = "dtpFrom";
            dtpFrom.ShadowDecoration.CustomizableEdges = customizableEdges12;
            dtpFrom.Size = new Size(264, 27);
            dtpFrom.TabIndex = 10128;
            dtpFrom.UseTransparentBackground = true;
            dtpFrom.Value = new DateTime(2025, 9, 5, 22, 19, 27, 530);
            // 
            // dtpTo
            // 
            dtpTo.Animated = true;
            dtpTo.AutoRoundedCorners = true;
            dtpTo.BackColor = Color.Transparent;
            dtpTo.BorderRadius = 12;
            dtpTo.Checked = true;
            dtpTo.CustomizableEdges = customizableEdges9;
            dtpTo.FillColor = SystemColors.ButtonHighlight;
            dtpTo.FocusedColor = Color.Linen;
            dtpTo.Font = new Font("Segoe UI", 12F);
            dtpTo.Format = DateTimePickerFormat.Long;
            dtpTo.Location = new Point(522, 131);
            dtpTo.Margin = new Padding(4);
            dtpTo.MaxDate = new DateTime(9998, 12, 31, 0, 0, 0, 0);
            dtpTo.MinDate = new DateTime(2000, 1, 1, 0, 0, 0, 0);
            dtpTo.Name = "dtpTo";
            dtpTo.ShadowDecoration.CustomizableEdges = customizableEdges10;
            dtpTo.Size = new Size(264, 27);
            dtpTo.TabIndex = 10129;
            dtpTo.UseTransparentBackground = true;
            dtpTo.Value = new DateTime(2025, 9, 5, 22, 19, 27, 530);
            // 
            // guna2Separator2
            // 
            guna2Separator2.FillColor = Color.FromArgb(255, 192, 128);
            guna2Separator2.Location = new Point(26, 84);
            guna2Separator2.Margin = new Padding(3, 2, 3, 2);
            guna2Separator2.Name = "guna2Separator2";
            guna2Separator2.Size = new Size(1024, 9);
            guna2Separator2.TabIndex = 10130;
            // 
            // btnGenerate
            // 
            btnGenerate.Animated = true;
            btnGenerate.BackColor = Color.Transparent;
            btnGenerate.BorderColor = Color.FromArgb(50, 255, 255, 255);
            btnGenerate.BorderRadius = 15;
            btnGenerate.BorderThickness = 1;
            btnGenerate.Cursor = Cursors.Hand;
            btnGenerate.CustomizableEdges = customizableEdges7;
            btnGenerate.DisabledState.BorderColor = Color.DarkGray;
            btnGenerate.DisabledState.CustomBorderColor = Color.DarkGray;
            btnGenerate.DisabledState.FillColor = Color.FromArgb(169, 169, 169);
            btnGenerate.DisabledState.ForeColor = Color.FromArgb(141, 141, 141);
            btnGenerate.FillColor = Color.FromArgb(255, 192, 128);
            btnGenerate.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnGenerate.ForeColor = Color.White;
            btnGenerate.HoverState.FillColor = Color.FromArgb(110, 255, 235, 220);
            btnGenerate.HoverState.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            btnGenerate.HoverState.ForeColor = Color.White;
            btnGenerate.ImageAlign = HorizontalAlignment.Left;
            btnGenerate.ImageSize = new Size(35, 35);
            btnGenerate.IndicateFocus = true;
            btnGenerate.Location = new Point(841, 130);
            btnGenerate.Margin = new Padding(3, 2, 3, 2);
            btnGenerate.Name = "btnGenerate";
            btnGenerate.PressedColor = Color.FromArgb(130, 235, 200, 180);
            btnGenerate.PressedDepth = 6;
            btnGenerate.ShadowDecoration.BorderRadius = 20;
            btnGenerate.ShadowDecoration.Color = Color.FromArgb(30, 0, 0, 0);
            btnGenerate.ShadowDecoration.CustomizableEdges = customizableEdges8;
            btnGenerate.ShadowDecoration.Depth = 5;
            btnGenerate.ShadowDecoration.Enabled = true;
            btnGenerate.Size = new Size(175, 34);
            btnGenerate.TabIndex = 10131;
            btnGenerate.Text = "Generate Report";
            btnGenerate.UseTransparentBackground = true;
            // 
            // cbTripSummary
            // 
            cbTripSummary.AutoSize = true;
            cbTripSummary.CheckedState.BorderColor = Color.FromArgb(255, 192, 128);
            cbTripSummary.CheckedState.BorderRadius = 0;
            cbTripSummary.CheckedState.BorderThickness = 0;
            cbTripSummary.CheckedState.FillColor = Color.FromArgb(255, 192, 128);
            cbTripSummary.Font = new Font("Segoe UI Variable Text", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            cbTripSummary.ForeColor = Color.FromArgb(128, 64, 0);
            cbTripSummary.Location = new Point(181, 165);
            cbTripSummary.Margin = new Padding(3, 2, 3, 2);
            cbTripSummary.Name = "cbTripSummary";
            cbTripSummary.Size = new Size(112, 23);
            cbTripSummary.TabIndex = 10132;
            cbTripSummary.Text = "Trip Summary";
            cbTripSummary.UncheckedState.BorderColor = Color.FromArgb(255, 192, 128);
            cbTripSummary.UncheckedState.BorderRadius = 0;
            cbTripSummary.UncheckedState.BorderThickness = 0;
            cbTripSummary.UncheckedState.FillColor = Color.Linen;
            // 
            // cbReservationReport
            // 
            cbReservationReport.AutoSize = true;
            cbReservationReport.CheckedState.BorderColor = Color.FromArgb(255, 192, 128);
            cbReservationReport.CheckedState.BorderRadius = 0;
            cbReservationReport.CheckedState.BorderThickness = 0;
            cbReservationReport.CheckedState.FillColor = Color.FromArgb(255, 192, 128);
            cbReservationReport.Font = new Font("Segoe UI Variable Text", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            cbReservationReport.ForeColor = Color.FromArgb(128, 64, 0);
            cbReservationReport.Location = new Point(336, 165);
            cbReservationReport.Margin = new Padding(3, 2, 3, 2);
            cbReservationReport.Name = "cbReservationReport";
            cbReservationReport.Size = new Size(144, 23);
            cbReservationReport.TabIndex = 10133;
            cbReservationReport.Text = "Reservation Report";
            cbReservationReport.UncheckedState.BorderColor = Color.FromArgb(255, 192, 128);
            cbReservationReport.UncheckedState.BorderRadius = 0;
            cbReservationReport.UncheckedState.BorderThickness = 0;
            cbReservationReport.UncheckedState.FillColor = Color.Linen;
            // 
            // cbRevenueReport
            // 
            cbRevenueReport.AutoSize = true;
            cbRevenueReport.CheckedState.BorderColor = Color.FromArgb(255, 192, 128);
            cbRevenueReport.CheckedState.BorderRadius = 0;
            cbRevenueReport.CheckedState.BorderThickness = 0;
            cbRevenueReport.CheckedState.FillColor = Color.FromArgb(255, 192, 128);
            cbRevenueReport.Font = new Font("Segoe UI Variable Text", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            cbRevenueReport.ForeColor = Color.FromArgb(128, 64, 0);
            cbRevenueReport.Location = new Point(524, 165);
            cbRevenueReport.Margin = new Padding(3, 2, 3, 2);
            cbRevenueReport.Name = "cbRevenueReport";
            cbRevenueReport.Size = new Size(125, 23);
            cbRevenueReport.TabIndex = 10134;
            cbRevenueReport.Text = "Revenue Report";
            cbRevenueReport.UncheckedState.BorderColor = Color.FromArgb(255, 192, 128);
            cbRevenueReport.UncheckedState.BorderRadius = 0;
            cbRevenueReport.UncheckedState.BorderThickness = 0;
            cbRevenueReport.UncheckedState.FillColor = Color.Linen;
            // 
            // cbBusPerformance
            // 
            cbBusPerformance.AutoSize = true;
            cbBusPerformance.CheckedState.BorderColor = Color.FromArgb(255, 192, 128);
            cbBusPerformance.CheckedState.BorderRadius = 0;
            cbBusPerformance.CheckedState.BorderThickness = 0;
            cbBusPerformance.CheckedState.FillColor = Color.FromArgb(255, 192, 128);
            cbBusPerformance.Font = new Font("Segoe UI Variable Text", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            cbBusPerformance.ForeColor = Color.FromArgb(128, 64, 0);
            cbBusPerformance.Location = new Point(687, 165);
            cbBusPerformance.Margin = new Padding(3, 2, 3, 2);
            cbBusPerformance.Name = "cbBusPerformance";
            cbBusPerformance.Size = new Size(130, 23);
            cbBusPerformance.TabIndex = 10135;
            cbBusPerformance.Text = "Bus Performance";
            cbBusPerformance.UncheckedState.BorderColor = Color.FromArgb(255, 192, 128);
            cbBusPerformance.UncheckedState.BorderRadius = 0;
            cbBusPerformance.UncheckedState.BorderThickness = 0;
            cbBusPerformance.UncheckedState.FillColor = Color.Linen;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 12F);
            label4.ForeColor = Color.FromArgb(128, 64, 0);
            label4.Location = new Point(55, 165);
            label4.Margin = new Padding(4, 0, 4, 0);
            label4.Name = "label4";
            label4.Size = new Size(96, 21);
            label4.TabIndex = 10136;
            label4.Text = "Report Type:";
            // 
            // guna2Separator3
            // 
            guna2Separator3.FillColor = Color.FromArgb(255, 192, 128);
            guna2Separator3.Location = new Point(26, 222);
            guna2Separator3.Margin = new Padding(3, 2, 3, 2);
            guna2Separator3.Name = "guna2Separator3";
            guna2Separator3.Size = new Size(1024, 9);
            guna2Separator3.TabIndex = 10137;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 15F);
            label5.ForeColor = Color.FromArgb(128, 64, 0);
            label5.Location = new Point(55, 253);
            label5.Margin = new Padding(4, 0, 4, 0);
            label5.Name = "label5";
            label5.Size = new Size(136, 28);
            label5.TabIndex = 10138;
            label5.Text = "Total Revenue:";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI", 15F);
            label6.ForeColor = Color.FromArgb(128, 64, 0);
            label6.Location = new Point(55, 292);
            label6.Margin = new Padding(4, 0, 4, 0);
            label6.Name = "label6";
            label6.Size = new Size(103, 28);
            label6.TabIndex = 10139;
            label6.Text = "Total Trips:";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Segoe UI", 15F);
            label7.ForeColor = Color.FromArgb(128, 64, 0);
            label7.Location = new Point(55, 331);
            label7.Margin = new Padding(4, 0, 4, 0);
            label7.Name = "label7";
            label7.Size = new Size(172, 28);
            label7.TabIndex = 10140;
            label7.Text = "Total Reservations:";
            // 
            // lblTotalReservations
            // 
            lblTotalReservations.AutoSize = true;
            lblTotalReservations.Font = new Font("Segoe UI", 15F);
            lblTotalReservations.ForeColor = Color.FromArgb(128, 64, 0);
            lblTotalReservations.Location = new Point(278, 331);
            lblTotalReservations.Margin = new Padding(4, 0, 4, 0);
            lblTotalReservations.Name = "lblTotalReservations";
            lblTotalReservations.Size = new Size(16, 28);
            lblTotalReservations.TabIndex = 10141;
            lblTotalReservations.Text = ".";
            // 
            // lblTotalTrips
            // 
            lblTotalTrips.AutoSize = true;
            lblTotalTrips.Font = new Font("Segoe UI", 15F);
            lblTotalTrips.ForeColor = Color.FromArgb(128, 64, 0);
            lblTotalTrips.Location = new Point(277, 292);
            lblTotalTrips.Margin = new Padding(4, 0, 4, 0);
            lblTotalTrips.Name = "lblTotalTrips";
            lblTotalTrips.Size = new Size(16, 28);
            lblTotalTrips.TabIndex = 10142;
            lblTotalTrips.Text = ".";
            // 
            // lblTotalRevenue
            // 
            lblTotalRevenue.AutoSize = true;
            lblTotalRevenue.Font = new Font("Segoe UI", 15F);
            lblTotalRevenue.ForeColor = Color.FromArgb(128, 64, 0);
            lblTotalRevenue.Location = new Point(278, 253);
            lblTotalRevenue.Margin = new Padding(4, 0, 4, 0);
            lblTotalRevenue.Name = "lblTotalRevenue";
            lblTotalRevenue.Size = new Size(16, 28);
            lblTotalRevenue.TabIndex = 10143;
            lblTotalRevenue.Text = ".";
            // 
            // ReportsForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(1081, 685);
            Controls.Add(lblTotalRevenue);
            Controls.Add(lblTotalTrips);
            Controls.Add(lblTotalReservations);
            Controls.Add(label7);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(guna2Separator3);
            Controls.Add(label4);
            Controls.Add(cbBusPerformance);
            Controls.Add(cbRevenueReport);
            Controls.Add(cbReservationReport);
            Controls.Add(cbTripSummary);
            Controls.Add(btnGenerate);
            Controls.Add(guna2Separator2);
            Controls.Add(dtpTo);
            Controls.Add(dtpFrom);
            Controls.Add(label3);
            Controls.Add(label1);
            Controls.Add(label2);
            FormBorderStyle = FormBorderStyle.None;
            Margin = new Padding(4);
            Name = "ReportsForm";
            Text = "ReportsForm";
            Load += ReportsForm_Load;
            ResumeLayout(false);
            PerformLayout();

        }

        #endregion

        private Guna.UI2.WinForms.Guna2Elipse guna2Elipse1;
        private Label label1;
        private Label label3;
        private Label label2;
        private Guna.UI2.WinForms.Guna2Separator guna2Separator2;
        private Guna.UI2.WinForms.Guna2DateTimePicker dtpTo;
        private Guna.UI2.WinForms.Guna2DateTimePicker dtpFrom;
        private Guna.UI2.WinForms.Guna2Button btnGenerate;
        private Label label4;
        private Guna.UI2.WinForms.Guna2CheckBox cbBusPerformance;
        private Guna.UI2.WinForms.Guna2CheckBox cbRevenueReport;
        private Guna.UI2.WinForms.Guna2CheckBox cbReservationReport;
        private Guna.UI2.WinForms.Guna2CheckBox cbTripSummary;
        private Label lblTotalRevenue;
        private Label lblTotalTrips;
        private Label lblTotalReservations;
        private Label label7;
        private Label label6;
        private Label label5;
        private Guna.UI2.WinForms.Guna2Separator guna2Separator3;
    }
}