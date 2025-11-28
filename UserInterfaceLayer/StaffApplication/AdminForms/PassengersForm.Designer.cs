namespace UserInterfaceLayer.StaffApplication.Forms
{
    partial class PassengersForm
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
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges9 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges10 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges1 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges2 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle3 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle4 = new DataGridViewCellStyle();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges3 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges4 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges5 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges6 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges7 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(PassengersForm));
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges8 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            guna2Elipse1 = new Guna.UI2.WinForms.Guna2Elipse(components);
            guna2Panel1 = new Guna.UI2.WinForms.Guna2Panel();
            dgvDate = new Guna.UI2.WinForms.Guna2DateTimePicker();
            dgvPassengers = new Guna.UI2.WinForms.Guna2DataGridView();
            dgvReservationID = new DataGridViewTextBoxColumn();
            dgvPassenger = new DataGridViewTextBoxColumn();
            dgvRoute = new DataGridViewTextBoxColumn();
            dgvDeparture = new DataGridViewTextBoxColumn();
            dgvSeatNo = new DataGridViewTextBoxColumn();
            dgvPayment = new DataGridViewTextBoxColumn();
            dgvStatus = new DataGridViewTextBoxColumn();
            dgvAmount = new DataGridViewTextBoxColumn();
            cbStatus = new Guna.UI2.WinForms.Guna2ComboBox();
            btnAdd = new Guna.UI2.WinForms.Guna2Button();
            tbSearch = new Guna.UI2.WinForms.Guna2TextBox();
            guna2Separator1 = new Guna.UI2.WinForms.Guna2Separator();
            label1 = new Label();
            guna2Panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvPassengers).BeginInit();
            SuspendLayout();
            // 
            // guna2Elipse1
            // 
            guna2Elipse1.BorderRadius = 50;
            guna2Elipse1.TargetControl = this;
            // 
            // guna2Panel1
            // 
            guna2Panel1.Controls.Add(dgvDate);
            guna2Panel1.Controls.Add(dgvPassengers);
            guna2Panel1.Controls.Add(cbStatus);
            guna2Panel1.Controls.Add(btnAdd);
            guna2Panel1.Controls.Add(tbSearch);
            guna2Panel1.CustomizableEdges = customizableEdges9;
            guna2Panel1.Location = new Point(-2, 117);
            guna2Panel1.Margin = new Padding(3, 4, 3, 4);
            guna2Panel1.Name = "guna2Panel1";
            guna2Panel1.ShadowDecoration.CustomizableEdges = customizableEdges10;
            guna2Panel1.Size = new Size(1238, 796);
            guna2Panel1.TabIndex = 10130;
            // 
            // dgvDate
            // 
            dgvDate.BorderColor = Color.FromArgb(108, 108, 108);
            dgvDate.BorderRadius = 10;
            dgvDate.BorderThickness = 1;
            dgvDate.Checked = true;
            dgvDate.CheckedState.BorderColor = Color.FromArgb(108, 108, 108);
            dgvDate.CustomizableEdges = customizableEdges1;
            dgvDate.FillColor = Color.White;
            dgvDate.Font = new Font("Segoe UI Variable Small", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dgvDate.Format = DateTimePickerFormat.Long;
            dgvDate.HoverState.BorderColor = Color.FromArgb(108, 108, 108);
            dgvDate.HoverState.FillColor = Color.White;
            dgvDate.HoverState.ForeColor = Color.FromArgb(60, 60, 60);
            dgvDate.Location = new Point(264, 11);
            dgvDate.MaxDate = new DateTime(9998, 12, 31, 0, 0, 0, 0);
            dgvDate.MinDate = new DateTime(1753, 1, 1, 0, 0, 0, 0);
            dgvDate.Name = "dgvDate";
            dgvDate.ShadowDecoration.CustomizableEdges = customizableEdges2;
            dgvDate.ShowUpDown = true;
            dgvDate.Size = new Size(306, 36);
            dgvDate.TabIndex = 10119;
            dgvDate.Value = new DateTime(2025, 11, 12, 16, 7, 42, 160);
            // 
            // dgvPassengers
            // 
            dgvPassengers.AllowUserToAddRows = false;
            dgvPassengers.AllowUserToDeleteRows = false;
            dataGridViewCellStyle1.BackColor = Color.White;
            dataGridViewCellStyle1.Font = new Font("Segoe UI Variable Small", 10.8F);
            dataGridViewCellStyle1.ForeColor = Color.FromArgb(108, 108, 108);
            dataGridViewCellStyle1.SelectionBackColor = Color.FromArgb(248, 243, 238);
            dataGridViewCellStyle1.SelectionForeColor = Color.FromArgb(108, 108, 108);
            dgvPassengers.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            dgvPassengers.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.Single;
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = Color.White;
            dataGridViewCellStyle2.Font = new Font("Segoe UI Variable Small", 10.8F);
            dataGridViewCellStyle2.ForeColor = Color.FromArgb(60, 60, 60);
            dataGridViewCellStyle2.SelectionBackColor = Color.FromArgb(248, 243, 238);
            dataGridViewCellStyle2.SelectionForeColor = Color.FromArgb(60, 60, 60);
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.True;
            dgvPassengers.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            dgvPassengers.ColumnHeadersHeight = 29;
            dgvPassengers.Columns.AddRange(new DataGridViewColumn[] { dgvReservationID, dgvPassenger, dgvRoute, dgvDeparture, dgvSeatNo, dgvPayment, dgvStatus, dgvAmount });
            dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = Color.White;
            dataGridViewCellStyle3.Font = new Font("Segoe UI Variable Small", 10.8F);
            dataGridViewCellStyle3.ForeColor = Color.FromArgb(60, 60, 60);
            dataGridViewCellStyle3.SelectionBackColor = Color.FromArgb(248, 243, 238);
            dataGridViewCellStyle3.SelectionForeColor = Color.FromArgb(60, 60, 60);
            dataGridViewCellStyle3.WrapMode = DataGridViewTriState.False;
            dgvPassengers.DefaultCellStyle = dataGridViewCellStyle3;
            dgvPassengers.EnableHeadersVisualStyles = true;
            dgvPassengers.GridColor = Color.FromArgb(108, 108, 108);
            dgvPassengers.Location = new Point(16, 57);
            dgvPassengers.Name = "dgvPassengers";
            dgvPassengers.ReadOnly = true;
            dgvPassengers.RowHeadersBorderStyle = DataGridViewHeaderBorderStyle.Single;
            dataGridViewCellStyle4.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle4.BackColor = Color.White;
            dataGridViewCellStyle4.Font = new Font("Segoe UI Variable Small", 10.8F);
            dataGridViewCellStyle4.ForeColor = Color.FromArgb(60, 60, 60);
            dataGridViewCellStyle4.SelectionBackColor = Color.FromArgb(248, 243, 238);
            dataGridViewCellStyle4.SelectionForeColor = Color.FromArgb(60, 60, 60);
            dataGridViewCellStyle4.WrapMode = DataGridViewTriState.True;
            dgvPassengers.RowHeadersDefaultCellStyle = dataGridViewCellStyle4;
            dgvPassengers.RowHeadersVisible = false;
            dgvPassengers.RowHeadersWidth = 51;
            dgvPassengers.RowHeadersWidthSizeMode = DataGridViewRowHeadersWidthSizeMode.DisableResizing;
            dgvPassengers.Size = new Size(1206, 724);
            dgvPassengers.TabIndex = 10117;
            dgvPassengers.ThemeStyle.AlternatingRowsStyle.BackColor = Color.White;
            dgvPassengers.ThemeStyle.AlternatingRowsStyle.Font = null;
            dgvPassengers.ThemeStyle.AlternatingRowsStyle.ForeColor = Color.Empty;
            dgvPassengers.ThemeStyle.AlternatingRowsStyle.SelectionBackColor = Color.Empty;
            dgvPassengers.ThemeStyle.AlternatingRowsStyle.SelectionForeColor = Color.Empty;
            dgvPassengers.ThemeStyle.BackColor = Color.White;
            dgvPassengers.ThemeStyle.GridColor = Color.FromArgb(108, 108, 108);
            dgvPassengers.ThemeStyle.HeaderStyle.BackColor = Color.SeaShell;
            dgvPassengers.ThemeStyle.HeaderStyle.BorderStyle = DataGridViewHeaderBorderStyle.Single;
            dgvPassengers.ThemeStyle.HeaderStyle.Font = new Font("Segoe UI", 9F);
            dgvPassengers.ThemeStyle.HeaderStyle.ForeColor = Color.White;
            dgvPassengers.ThemeStyle.HeaderStyle.HeaightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgvPassengers.ThemeStyle.HeaderStyle.Height = 29;
            dgvPassengers.ThemeStyle.ReadOnly = true;
            dgvPassengers.ThemeStyle.RowsStyle.BackColor = Color.White;
            dgvPassengers.ThemeStyle.RowsStyle.BorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgvPassengers.ThemeStyle.RowsStyle.Font = new Font("Segoe UI", 9F);
            dgvPassengers.ThemeStyle.RowsStyle.ForeColor = Color.FromArgb(128, 64, 0);
            dgvPassengers.ThemeStyle.RowsStyle.Height = 29;
            dgvPassengers.ThemeStyle.RowsStyle.SelectionBackColor = Color.FromArgb(255, 224, 192);
            dgvPassengers.ThemeStyle.RowsStyle.SelectionForeColor = Color.FromArgb(128, 64, 0);
            dgvPassengers.UseWaitCursor = true;
            // 
            // dgvReservationID
            // 
            dgvReservationID.HeaderText = "Reservation ID";
            dgvReservationID.MinimumWidth = 6;
            dgvReservationID.Name = "dgvReservationID";
            dgvReservationID.ReadOnly = true;
            // 
            // dgvPassenger
            // 
            dgvPassenger.HeaderText = "Passenger";
            dgvPassenger.MinimumWidth = 6;
            dgvPassenger.Name = "dgvPassenger";
            dgvPassenger.ReadOnly = true;
            // 
            // dgvRoute
            // 
            dgvRoute.HeaderText = "Route";
            dgvRoute.MinimumWidth = 6;
            dgvRoute.Name = "dgvRoute";
            dgvRoute.ReadOnly = true;
            // 
            // dgvDeparture
            // 
            dgvDeparture.HeaderText = "Departure";
            dgvDeparture.MinimumWidth = 6;
            dgvDeparture.Name = "dgvDeparture";
            dgvDeparture.ReadOnly = true;
            // 
            // dgvSeatNo
            // 
            dgvSeatNo.HeaderText = "Seat No.";
            dgvSeatNo.MinimumWidth = 6;
            dgvSeatNo.Name = "dgvSeatNo";
            dgvSeatNo.ReadOnly = true;
            // 
            // dgvPayment
            // 
            dgvPayment.HeaderText = "Payment";
            dgvPayment.MinimumWidth = 6;
            dgvPayment.Name = "dgvPayment";
            dgvPayment.ReadOnly = true;
            // 
            // dgvStatus
            // 
            dgvStatus.HeaderText = "Status";
            dgvStatus.MinimumWidth = 6;
            dgvStatus.Name = "dgvStatus";
            dgvStatus.ReadOnly = true;
            // 
            // dgvAmount
            // 
            dgvAmount.HeaderText = "Amount";
            dgvAmount.MinimumWidth = 6;
            dgvAmount.Name = "dgvAmount";
            dgvAmount.ReadOnly = true;
            // 
            // cbStatus
            // 
            cbStatus.BackColor = Color.Transparent;
            cbStatus.BorderColor = Color.FromArgb(108, 108, 108);
            cbStatus.BorderRadius = 10;
            cbStatus.CustomizableEdges = customizableEdges3;
            cbStatus.DrawMode = DrawMode.OwnerDrawFixed;
            cbStatus.DropDownStyle = ComboBoxStyle.DropDownList;
            cbStatus.FocusedColor = Color.FromArgb(108, 108, 108);
            cbStatus.FocusedState.BorderColor = Color.FromArgb(108, 108, 108);
            cbStatus.Font = new Font("Segoe UI Variable Small", 12F);
            cbStatus.ForeColor = Color.FromArgb(60, 60, 60);
            cbStatus.HoverState.BorderColor = Color.FromArgb(108, 108, 108);
            cbStatus.ItemHeight = 30;
            cbStatus.ItemsAppearance.ForeColor = Color.FromArgb(60, 60, 60);
            cbStatus.ItemsAppearance.SelectedForeColor = Color.FromArgb(26, 26, 26);
            cbStatus.Location = new Point(577, 11);
            cbStatus.Name = "cbStatus";
            cbStatus.ShadowDecoration.CustomizableEdges = customizableEdges4;
            cbStatus.Size = new Size(229, 36);
            cbStatus.TabIndex = 10118;
            cbStatus.TextOffset = new Point(5, 0);
            // 
            // btnAdd
            // 
            btnAdd.BackColor = Color.Transparent;
            btnAdd.BorderColor = Color.FromArgb(214, 92, 0);
            btnAdd.BorderRadius = 10;
            btnAdd.BorderThickness = 1;
            btnAdd.CustomizableEdges = customizableEdges5;
            btnAdd.DisabledState.BorderColor = Color.DarkGray;
            btnAdd.DisabledState.CustomBorderColor = Color.DarkGray;
            btnAdd.DisabledState.FillColor = Color.FromArgb(169, 169, 169);
            btnAdd.DisabledState.ForeColor = Color.FromArgb(141, 141, 141);
            btnAdd.FillColor = Color.FromArgb(232, 105, 21);
            btnAdd.Font = new Font("Segoe UI Variable Small Semibol", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnAdd.ForeColor = Color.White;
            btnAdd.HoverState.FillColor = Color.FromArgb(244, 124, 35);
            btnAdd.HoverState.Font = new Font("Segoe UI Variable Small Semibol", 10.8F, FontStyle.Bold);
            btnAdd.HoverState.ForeColor = Color.White;
            btnAdd.Location = new Point(1041, 11);
            btnAdd.Name = "btnAdd";
            btnAdd.PressedColor = Color.FromArgb(201, 85, 0);
            btnAdd.PressedDepth = 0;
            btnAdd.ShadowDecoration.BorderRadius = 10;
            btnAdd.ShadowDecoration.Color = Color.FromArgb(0, 0, 0, 2);
            btnAdd.ShadowDecoration.CustomizableEdges = customizableEdges6;
            btnAdd.ShadowDecoration.Depth = 5;
            btnAdd.ShadowDecoration.Enabled = true;
            btnAdd.Size = new Size(181, 36);
            btnAdd.TabIndex = 10121;
            btnAdd.Text = "Add Passenger";
            // 
            // tbSearch
            // 
            tbSearch.BorderColor = Color.FromArgb(108, 108, 108);
            tbSearch.BorderRadius = 10;
            tbSearch.CustomizableEdges = customizableEdges7;
            tbSearch.DefaultText = "";
            tbSearch.DisabledState.BorderColor = Color.FromArgb(208, 208, 208);
            tbSearch.DisabledState.FillColor = Color.FromArgb(226, 226, 226);
            tbSearch.DisabledState.ForeColor = Color.FromArgb(138, 138, 138);
            tbSearch.DisabledState.PlaceholderForeColor = Color.FromArgb(138, 138, 138);
            tbSearch.FocusedState.BorderColor = Color.FromArgb(108, 108, 108);
            tbSearch.Font = new Font("Segoe UI Variable Small", 10.2F);
            tbSearch.ForeColor = Color.FromArgb(60, 60, 60);
            tbSearch.HoverState.BorderColor = Color.FromArgb(108, 108, 108);
            tbSearch.IconLeft = (Image)resources.GetObject("tbSearch.IconLeft");
            tbSearch.IconLeftOffset = new Point(5, 0);
            tbSearch.Location = new Point(18, 11);
            tbSearch.Margin = new Padding(6, 7, 6, 7);
            tbSearch.Name = "tbSearch";
            tbSearch.PlaceholderForeColor = Color.FromArgb(60, 60, 60);
            tbSearch.PlaceholderText = "Search";
            tbSearch.SelectedText = "";
            tbSearch.ShadowDecoration.CustomizableEdges = customizableEdges8;
            tbSearch.Size = new Size(237, 36);
            tbSearch.TabIndex = 10120;
            tbSearch.TextChanged += tbSearch_TextChanged;
            // 
            // guna2Separator1
            // 
            guna2Separator1.FillColor = Color.FromArgb(108, 108, 108);
            guna2Separator1.Location = new Point(13, 100);
            guna2Separator1.Name = "guna2Separator1";
            guna2Separator1.Size = new Size(1206, 11);
            guna2Separator1.TabIndex = 10129;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI Variable Display", 36F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.FromArgb(26, 26, 26);
            label1.Location = new Point(14, 12);
            label1.Name = "label1";
            label1.Size = new Size(348, 80);
            label1.TabIndex = 10128;
            label1.Text = "Passengers";
            // 
            // PassengersForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(1235, 913);
            Controls.Add(guna2Panel1);
            Controls.Add(guna2Separator1);
            Controls.Add(label1);
            FormBorderStyle = FormBorderStyle.None;
            Margin = new Padding(5, 5, 5, 5);
            Name = "PassengersForm";
            Text = "PassengersForm";
            Load += PassengersForm_Load;
            guna2Panel1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvPassengers).EndInit();
            ResumeLayout(false);
            PerformLayout();

        }

        #endregion
        private Guna.UI2.WinForms.Guna2Elipse guna2Elipse1;
        private Guna.UI2.WinForms.Guna2Panel guna2Panel1;
        private Guna.UI2.WinForms.Guna2DateTimePicker dgvDate;
        private Guna.UI2.WinForms.Guna2DataGridView dgvPassengers;
        private DataGridViewTextBoxColumn dgvReservationID;
        private DataGridViewTextBoxColumn dgvPassenger;
        private DataGridViewTextBoxColumn dgvRoute;
        private DataGridViewTextBoxColumn dgvDeparture;
        private DataGridViewTextBoxColumn dgvSeatNo;
        private DataGridViewTextBoxColumn dgvPayment;
        private DataGridViewTextBoxColumn dgvStatus;
        private DataGridViewTextBoxColumn dgvAmount;
        private Guna.UI2.WinForms.Guna2ComboBox cbStatus;
        private Guna.UI2.WinForms.Guna2Button btnAdd;
        private Guna.UI2.WinForms.Guna2TextBox tbSearch;
        private Guna.UI2.WinForms.Guna2Separator guna2Separator1;
        private Label label1;
    }
}