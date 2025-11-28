namespace UserInterfaceLayer.StaffApplication.Forms
{
    partial class ReservationsForm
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
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle3 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle4 = new DataGridViewCellStyle();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges9 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ReservationsForm));
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges10 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges5 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges6 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges11 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges12 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges1 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges2 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges3 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges4 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges7 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges8 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges13 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges14 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            guna2Elipse1 = new Guna.UI2.WinForms.Guna2Elipse(components);
            dgvReservations = new Guna.UI2.WinForms.Guna2DataGridView();
            tbSearch = new Guna.UI2.WinForms.Guna2TextBox();
            btnAdd = new Guna.UI2.WinForms.Guna2Button();
            label1 = new Label();
            resList = new Guna.UI2.WinForms.Guna2Panel();
            btnCancelRes = new Guna.UI2.WinForms.Guna2Button();
            guna2DateTimePicker1 = new Guna.UI2.WinForms.Guna2DateTimePicker();
            btnResched = new Guna.UI2.WinForms.Guna2Button();
            resPanel = new Guna.UI2.WinForms.Guna2Panel();
            dgvReservationID = new DataGridViewTextBoxColumn();
            dgvContactName = new DataGridViewTextBoxColumn();
            dgvEmail = new DataGridViewTextBoxColumn();
            dgvContactNo = new DataGridViewTextBoxColumn();
            dgvStatus = new DataGridViewTextBoxColumn();
            DateCreated = new DataGridViewTextBoxColumn();
            ((System.ComponentModel.ISupportInitialize)dgvReservations).BeginInit();
            resList.SuspendLayout();
            resPanel.SuspendLayout();
            SuspendLayout();
            // 
            // guna2Elipse1
            // 
            guna2Elipse1.BorderRadius = 50;
            guna2Elipse1.TargetControl = this;
            // 
            // dgvReservations
            // 
            dgvReservations.AllowUserToAddRows = false;
            dgvReservations.AllowUserToDeleteRows = false;
            dataGridViewCellStyle1.BackColor = Color.White;
            dataGridViewCellStyle1.Font = new Font("Segoe UI Variable Small", 10.8F);
            dataGridViewCellStyle1.ForeColor = Color.FromArgb(26, 26, 26);
            dataGridViewCellStyle1.SelectionBackColor = Color.FromArgb(248, 243, 238);
            dataGridViewCellStyle1.SelectionForeColor = Color.FromArgb(26, 26, 26);
            dgvReservations.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            dgvReservations.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.Single;
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = Color.White;
            dataGridViewCellStyle2.Font = new Font("Segoe UI Variable Small", 10.8F);
            dataGridViewCellStyle2.ForeColor = Color.FromArgb(26, 26, 26);
            dataGridViewCellStyle2.SelectionBackColor = Color.FromArgb(248, 243, 238);
            dataGridViewCellStyle2.SelectionForeColor = Color.FromArgb(26, 26, 26);
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.True;
            dgvReservations.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            dgvReservations.ColumnHeadersHeight = 40;
            dgvReservations.Columns.AddRange(new DataGridViewColumn[] { dgvReservationID, dgvContactName, dgvEmail, dgvContactNo, dgvStatus, DateCreated });
            dgvReservations.Cursor = Cursors.Hand;
            dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = Color.White;
            dataGridViewCellStyle3.Font = new Font("Segoe UI Variable Small", 10.8F);
            dataGridViewCellStyle3.ForeColor = Color.FromArgb(26, 26, 26);
            dataGridViewCellStyle3.SelectionBackColor = Color.FromArgb(248, 243, 238);
            dataGridViewCellStyle3.SelectionForeColor = Color.FromArgb(26, 26, 26);
            dataGridViewCellStyle3.WrapMode = DataGridViewTriState.False;
            dgvReservations.DefaultCellStyle = dataGridViewCellStyle3;
            dgvReservations.EnableHeadersVisualStyles = true;
            dgvReservations.GridColor = Color.FromArgb(108, 108, 108);
            dgvReservations.Location = new Point(19, 67);
            dgvReservations.Name = "dgvReservations";
            dgvReservations.ReadOnly = true;
            dgvReservations.RowHeadersBorderStyle = DataGridViewHeaderBorderStyle.Single;
            dataGridViewCellStyle4.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle4.BackColor = Color.White;
            dataGridViewCellStyle4.Font = new Font("Segoe UI Variable Small", 10.8F);
            dataGridViewCellStyle4.ForeColor = Color.FromArgb(26, 26, 26);
            dataGridViewCellStyle4.SelectionBackColor = Color.FromArgb(248, 243, 238);
            dataGridViewCellStyle4.SelectionForeColor = Color.FromArgb(26, 26, 26);
            dataGridViewCellStyle4.WrapMode = DataGridViewTriState.True;
            dgvReservations.RowHeadersDefaultCellStyle = dataGridViewCellStyle4;
            dgvReservations.RowHeadersVisible = false;
            dgvReservations.RowHeadersWidth = 55;
            dgvReservations.RowTemplate.Height = 35;
            dgvReservations.RowTemplate.Resizable = DataGridViewTriState.False;
            dgvReservations.Size = new Size(1261, 613);
            dgvReservations.TabIndex = 10117;
            dgvReservations.ThemeStyle.AlternatingRowsStyle.BackColor = Color.White;
            dgvReservations.ThemeStyle.AlternatingRowsStyle.Font = null;
            dgvReservations.ThemeStyle.AlternatingRowsStyle.ForeColor = Color.Empty;
            dgvReservations.ThemeStyle.AlternatingRowsStyle.SelectionBackColor = Color.Empty;
            dgvReservations.ThemeStyle.AlternatingRowsStyle.SelectionForeColor = Color.Empty;
            dgvReservations.ThemeStyle.BackColor = Color.White;
            dgvReservations.ThemeStyle.GridColor = Color.FromArgb(108, 108, 108);
            dgvReservations.ThemeStyle.HeaderStyle.BackColor = Color.SeaShell;
            dgvReservations.ThemeStyle.HeaderStyle.BorderStyle = DataGridViewHeaderBorderStyle.Single;
            dgvReservations.ThemeStyle.HeaderStyle.Font = new Font("Segoe UI", 9F);
            dgvReservations.ThemeStyle.HeaderStyle.ForeColor = Color.White;
            dgvReservations.ThemeStyle.HeaderStyle.HeaightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgvReservations.ThemeStyle.HeaderStyle.Height = 40;
            dgvReservations.ThemeStyle.ReadOnly = true;
            dgvReservations.ThemeStyle.RowsStyle.BackColor = Color.White;
            dgvReservations.ThemeStyle.RowsStyle.BorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgvReservations.ThemeStyle.RowsStyle.Font = new Font("Segoe UI", 9F);
            dgvReservations.ThemeStyle.RowsStyle.ForeColor = Color.FromArgb(128, 64, 0);
            dgvReservations.ThemeStyle.RowsStyle.Height = 35;
            dgvReservations.ThemeStyle.RowsStyle.SelectionBackColor = Color.FromArgb(255, 224, 192);
            dgvReservations.ThemeStyle.RowsStyle.SelectionForeColor = Color.FromArgb(128, 64, 0);
            dgvReservations.CellContentClick += dgvReservations_CellContentClick;
            // 
            // tbSearch
            // 
            tbSearch.BorderColor = Color.FromArgb(108, 108, 108);
            tbSearch.BorderRadius = 10;
            tbSearch.Cursor = Cursors.Hand;
            tbSearch.CustomizableEdges = customizableEdges9;
            tbSearch.DefaultText = "";
            tbSearch.DisabledState.BorderColor = Color.FromArgb(208, 208, 208);
            tbSearch.DisabledState.FillColor = Color.FromArgb(226, 226, 226);
            tbSearch.DisabledState.ForeColor = Color.FromArgb(138, 138, 138);
            tbSearch.DisabledState.PlaceholderForeColor = Color.FromArgb(138, 138, 138);
            tbSearch.FocusedState.BorderColor = Color.FromArgb(232, 105, 21);
            tbSearch.Font = new Font("Segoe UI Variable Small", 10.2F);
            tbSearch.ForeColor = Color.FromArgb(60, 60, 60);
            tbSearch.HoverState.BorderColor = Color.FromArgb(232, 105, 21);
            tbSearch.IconLeft = (Image)resources.GetObject("tbSearch.IconLeft");
            tbSearch.IconLeftOffset = new Point(5, 0);
            tbSearch.Location = new Point(19, 21);
            tbSearch.Margin = new Padding(6, 7, 6, 7);
            tbSearch.Name = "tbSearch";
            tbSearch.PlaceholderForeColor = Color.FromArgb(60, 60, 60);
            tbSearch.PlaceholderText = "Search";
            tbSearch.SelectedText = "";
            tbSearch.ShadowDecoration.CustomizableEdges = customizableEdges10;
            tbSearch.Size = new Size(237, 36);
            tbSearch.TabIndex = 10120;
            tbSearch.TextChanged += tbSearch_TextChanged;
            // 
            // btnAdd
            // 
            btnAdd.BackColor = Color.Transparent;
            btnAdd.BorderColor = Color.FromArgb(214, 92, 0);
            btnAdd.BorderRadius = 10;
            btnAdd.BorderThickness = 1;
            btnAdd.Cursor = Cursors.Hand;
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
            btnAdd.Location = new Point(868, 21);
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
            btnAdd.Visible = false;
            btnAdd.Click += btnAdd_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI Variable Display", 36F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.FromArgb(26, 26, 26);
            label1.Location = new Point(11, 9);
            label1.Name = "label1";
            label1.Size = new Size(396, 80);
            label1.TabIndex = 10122;
            label1.Text = "Reservations";
            // 
            // resList
            // 
            resList.Controls.Add(btnCancelRes);
            resList.Controls.Add(guna2DateTimePicker1);
            resList.Controls.Add(btnAdd);
            resList.Controls.Add(btnResched);
            resList.Controls.Add(dgvReservations);
            resList.Controls.Add(tbSearch);
            resList.CustomizableEdges = customizableEdges11;
            resList.Location = new Point(3, 4);
            resList.Margin = new Padding(3, 4, 3, 4);
            resList.Name = "resList";
            resList.ShadowDecoration.CustomizableEdges = customizableEdges12;
            resList.Size = new Size(1299, 788);
            resList.TabIndex = 10124;
            // 
            // btnCancelRes
            // 
            btnCancelRes.BackColor = Color.Transparent;
            btnCancelRes.BorderColor = Color.FromArgb(214, 92, 0);
            btnCancelRes.BorderRadius = 10;
            btnCancelRes.BorderThickness = 1;
            btnCancelRes.Cursor = Cursors.Hand;
            btnCancelRes.CustomizableEdges = customizableEdges1;
            btnCancelRes.DisabledState.BorderColor = Color.DarkGray;
            btnCancelRes.DisabledState.CustomBorderColor = Color.DarkGray;
            btnCancelRes.DisabledState.FillColor = Color.FromArgb(169, 169, 169);
            btnCancelRes.DisabledState.ForeColor = Color.FromArgb(141, 141, 141);
            btnCancelRes.FillColor = Color.FromArgb(232, 105, 21);
            btnCancelRes.Font = new Font("Segoe UI Variable Small Semibol", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnCancelRes.ForeColor = Color.White;
            btnCancelRes.HoverState.FillColor = Color.FromArgb(244, 124, 35);
            btnCancelRes.HoverState.Font = new Font("Segoe UI Variable Small Semibol", 10.8F, FontStyle.Bold);
            btnCancelRes.HoverState.ForeColor = Color.White;
            btnCancelRes.Location = new Point(1055, 21);
            btnCancelRes.Name = "btnCancelRes";
            btnCancelRes.PressedColor = Color.FromArgb(201, 85, 0);
            btnCancelRes.PressedDepth = 0;
            btnCancelRes.ShadowDecoration.BorderRadius = 10;
            btnCancelRes.ShadowDecoration.Color = Color.FromArgb(0, 0, 0, 2);
            btnCancelRes.ShadowDecoration.CustomizableEdges = customizableEdges2;
            btnCancelRes.ShadowDecoration.Depth = 5;
            btnCancelRes.ShadowDecoration.Enabled = true;
            btnCancelRes.Size = new Size(225, 36);
            btnCancelRes.TabIndex = 10128;
            btnCancelRes.Text = "Cancel Reservation";
            btnCancelRes.Click += btnCancelRes_Click;
            // 
            // guna2DateTimePicker1
            // 
            guna2DateTimePicker1.BorderColor = Color.FromArgb(108, 108, 108);
            guna2DateTimePicker1.BorderRadius = 10;
            guna2DateTimePicker1.BorderThickness = 1;
            guna2DateTimePicker1.Checked = true;
            guna2DateTimePicker1.CheckedState.BorderColor = Color.FromArgb(108, 108, 108);
            guna2DateTimePicker1.Cursor = Cursors.Hand;
            guna2DateTimePicker1.CustomizableEdges = customizableEdges3;
            guna2DateTimePicker1.FillColor = Color.White;
            guna2DateTimePicker1.Font = new Font("Segoe UI Variable Small", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            guna2DateTimePicker1.Format = DateTimePickerFormat.Long;
            guna2DateTimePicker1.HoverState.BorderColor = Color.FromArgb(232, 105, 21);
            guna2DateTimePicker1.HoverState.FillColor = Color.White;
            guna2DateTimePicker1.HoverState.ForeColor = Color.FromArgb(60, 60, 60);
            guna2DateTimePicker1.Location = new Point(265, 21);
            guna2DateTimePicker1.MaxDate = new DateTime(9998, 12, 31, 0, 0, 0, 0);
            guna2DateTimePicker1.MinDate = new DateTime(1753, 1, 1, 0, 0, 0, 0);
            guna2DateTimePicker1.Name = "guna2DateTimePicker1";
            guna2DateTimePicker1.ShadowDecoration.CustomizableEdges = customizableEdges4;
            guna2DateTimePicker1.Size = new Size(306, 36);
            guna2DateTimePicker1.TabIndex = 10128;
            guna2DateTimePicker1.Value = new DateTime(2025, 11, 12, 16, 7, 42, 160);
            guna2DateTimePicker1.ValueChanged += guna2DateTimePicker1_ValueChanged;
            // 
            // btnResched
            // 
            btnResched.BackColor = Color.Transparent;
            btnResched.BorderColor = Color.FromArgb(201, 85, 0);
            btnResched.BorderRadius = 10;
            btnResched.BorderThickness = 1;
            btnResched.Cursor = Cursors.Hand;
            btnResched.CustomizableEdges = customizableEdges7;
            btnResched.DisabledState.BorderColor = Color.DarkGray;
            btnResched.DisabledState.CustomBorderColor = Color.DarkGray;
            btnResched.DisabledState.FillColor = Color.FromArgb(169, 169, 169);
            btnResched.DisabledState.ForeColor = Color.FromArgb(141, 141, 141);
            btnResched.FillColor = Color.White;
            btnResched.Font = new Font("Segoe UI Variable Small Semibol", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnResched.ForeColor = Color.FromArgb(201, 85, 0);
            btnResched.HoverState.FillColor = Color.FromArgb(253, 235, 221);
            btnResched.HoverState.Font = new Font("Segoe UI Variable Small Semibol", 10.8F, FontStyle.Bold);
            btnResched.HoverState.ForeColor = Color.FromArgb(201, 85, 0);
            btnResched.Location = new Point(632, 21);
            btnResched.Name = "btnResched";
            btnResched.PressedColor = Color.FromArgb(201, 85, 0);
            btnResched.PressedDepth = 0;
            btnResched.ShadowDecoration.BorderRadius = 10;
            btnResched.ShadowDecoration.Color = Color.FromArgb(0, 0, 0, 2);
            btnResched.ShadowDecoration.CustomizableEdges = customizableEdges8;
            btnResched.ShadowDecoration.Depth = 5;
            btnResched.ShadowDecoration.Enabled = true;
            btnResched.Size = new Size(230, 36);
            btnResched.TabIndex = 10126;
            btnResched.Text = "Reschedule Reservation";
            btnResched.Visible = false;
            btnResched.Click += btnResched_Click;
            // 
            // resPanel
            // 
            resPanel.Controls.Add(resList);
            resPanel.CustomizableEdges = customizableEdges13;
            resPanel.Location = new Point(-2, 92);
            resPanel.Name = "resPanel";
            resPanel.ShadowDecoration.CustomizableEdges = customizableEdges14;
            resPanel.Size = new Size(1305, 821);
            resPanel.TabIndex = 10127;
            // 
            // dgvReservationID
            // 
            dgvReservationID.HeaderText = "Reservation ID";
            dgvReservationID.MinimumWidth = 6;
            dgvReservationID.Name = "dgvReservationID";
            dgvReservationID.ReadOnly = true;
            // 
            // dgvContactName
            // 
            dgvContactName.HeaderText = "Contact Name";
            dgvContactName.MinimumWidth = 6;
            dgvContactName.Name = "dgvContactName";
            dgvContactName.ReadOnly = true;
            // 
            // dgvEmail
            // 
            dgvEmail.HeaderText = "Email";
            dgvEmail.MinimumWidth = 6;
            dgvEmail.Name = "dgvEmail";
            dgvEmail.ReadOnly = true;
            // 
            // dgvContactNo
            // 
            dgvContactNo.HeaderText = "Contact No.";
            dgvContactNo.MinimumWidth = 6;
            dgvContactNo.Name = "dgvContactNo";
            dgvContactNo.ReadOnly = true;
            // 
            // dgvStatus
            // 
            dgvStatus.HeaderText = "Status";
            dgvStatus.MinimumWidth = 6;
            dgvStatus.Name = "dgvStatus";
            dgvStatus.ReadOnly = true;
            // 
            // DateCreated
            // 
            DateCreated.HeaderText = "Date Created";
            DateCreated.MinimumWidth = 6;
            DateCreated.Name = "DateCreated";
            DateCreated.ReadOnly = true;
            // 
            // ReservationsForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(1305, 788);
            Controls.Add(resPanel);
            Controls.Add(label1);
            FormBorderStyle = FormBorderStyle.None;
            Margin = new Padding(5);
            Name = "ReservationsForm";
            Text = "z";
            Load += ReservationsForm_Load;
            ((System.ComponentModel.ISupportInitialize)dgvReservations).EndInit();
            resList.ResumeLayout(false);
            resPanel.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();

        }

        #endregion

        private Guna.UI2.WinForms.Guna2Elipse guna2Elipse1;
        private Guna.UI2.WinForms.Guna2DataGridView dgvReservations;
        private Guna.UI2.WinForms.Guna2TextBox tbSearch;
        private Guna.UI2.WinForms.Guna2Button btnAdd;
        private Label label1;
        private Guna.UI2.WinForms.Guna2Panel resList;
        private Guna.UI2.WinForms.Guna2Button btnCancel;
        private Guna.UI2.WinForms.Guna2Button btnResched;
        private Guna.UI2.WinForms.Guna2DateTimePicker guna2DateTimePicker1;
        private Guna.UI2.WinForms.Guna2Panel resPanel;
        private Guna.UI2.WinForms.Guna2Button btnCancelRes;
        private DataGridViewTextBoxColumn dgvReservationID;
        private DataGridViewTextBoxColumn dgvContactName;
        private DataGridViewTextBoxColumn dgvEmail;
        private DataGridViewTextBoxColumn dgvContactNo;
        private DataGridViewTextBoxColumn dgvStatus;
        private DataGridViewTextBoxColumn DateCreated;
        //private Guna.UI2.WinForms.Guna2Button btnCancel;
    }
}