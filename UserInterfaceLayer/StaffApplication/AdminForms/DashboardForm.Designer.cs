namespace UserInterfaceLayer.StaffApplication.Forms
{
    partial class DashboardForm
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
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges3 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges4 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges5 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(DashboardForm));
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges6 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle3 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle4 = new DataGridViewCellStyle();
            timer1 = new System.Windows.Forms.Timer(components);
            guna2Elipse1 = new Guna.UI2.WinForms.Guna2Elipse(components);
            label1 = new Label();
            guna2ShadowPanel5 = new Guna.UI2.WinForms.Guna2ShadowPanel();
            guna2ComboBox1 = new Guna.UI2.WinForms.Guna2ComboBox();
            cbStatus = new Guna.UI2.WinForms.Guna2ComboBox();
            tbSearch = new Guna.UI2.WinForms.Guna2TextBox();
            dgvDashboard = new Guna.UI2.WinForms.Guna2DataGridView();
            dgvTripID = new DataGridViewTextBoxColumn();
            dgvRoute = new DataGridViewTextBoxColumn();
            dgvBus = new DataGridViewTextBoxColumn();
            dgvBusType = new DataGridViewTextBoxColumn();
            dgvDriver = new DataGridViewTextBoxColumn();
            guna2Separator1 = new Guna.UI2.WinForms.Guna2Separator();
            refreshTimer = new System.Windows.Forms.Timer(components);
            flowLayoutPanel1 = new FlowLayoutPanel();
            guna2ShadowPanel5.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvDashboard).BeginInit();
            SuspendLayout();
            // 
            // timer1
            // 
            timer1.Enabled = true;
            timer1.Tick += timer1_Tick;
            // 
            // guna2Elipse1
            // 
            guna2Elipse1.BorderRadius = 30;
            guna2Elipse1.TargetControl = this;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI Variable Display", 36F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.FromArgb(26, 26, 26);
            label1.Location = new Point(10, 7);
            label1.Name = "label1";
            label1.Size = new Size(269, 64);
            label1.TabIndex = 10124;
            label1.Text = "Dashboard";
            // 
            // guna2ShadowPanel5
            // 
            guna2ShadowPanel5.BackColor = Color.Transparent;
            guna2ShadowPanel5.Controls.Add(guna2ComboBox1);
            guna2ShadowPanel5.Controls.Add(cbStatus);
            guna2ShadowPanel5.Controls.Add(tbSearch);
            guna2ShadowPanel5.Controls.Add(dgvDashboard);
            guna2ShadowPanel5.FillColor = Color.White;
            guna2ShadowPanel5.Location = new Point(10, 227);
            guna2ShadowPanel5.Margin = new Padding(3, 2, 3, 2);
            guna2ShadowPanel5.Name = "guna2ShadowPanel5";
            guna2ShadowPanel5.Radius = 1;
            guna2ShadowPanel5.ShadowColor = Color.Empty;
            guna2ShadowPanel5.ShadowDepth = 0;
            guna2ShadowPanel5.ShadowShift = 0;
            guna2ShadowPanel5.Size = new Size(1121, 415);
            guna2ShadowPanel5.TabIndex = 10137;
            // 
            // guna2ComboBox1
            // 
            guna2ComboBox1.BackColor = Color.Transparent;
            guna2ComboBox1.BorderColor = Color.FromArgb(108, 108, 108);
            guna2ComboBox1.BorderRadius = 10;
            guna2ComboBox1.Cursor = Cursors.Hand;
            guna2ComboBox1.CustomizableEdges = customizableEdges1;
            guna2ComboBox1.DrawMode = DrawMode.OwnerDrawFixed;
            guna2ComboBox1.DropDownStyle = ComboBoxStyle.DropDownList;
            guna2ComboBox1.FocusedColor = Color.FromArgb(232, 105, 21);
            guna2ComboBox1.FocusedState.BorderColor = Color.FromArgb(232, 105, 21);
            guna2ComboBox1.Font = new Font("Segoe UI Variable Small", 12F);
            guna2ComboBox1.ForeColor = Color.FromArgb(60, 60, 60);
            guna2ComboBox1.HoverState.BorderColor = Color.FromArgb(232, 105, 21);
            guna2ComboBox1.ItemHeight = 30;
            guna2ComboBox1.ItemsAppearance.ForeColor = Color.FromArgb(60, 60, 60);
            guna2ComboBox1.ItemsAppearance.SelectedForeColor = Color.FromArgb(26, 26, 26);
            guna2ComboBox1.Location = new Point(433, 2);
            guna2ComboBox1.Margin = new Padding(3, 2, 3, 2);
            guna2ComboBox1.Name = "guna2ComboBox1";
            guna2ComboBox1.ShadowDecoration.CustomizableEdges = customizableEdges2;
            guna2ComboBox1.Size = new Size(207, 36);
            guna2ComboBox1.TabIndex = 10131;
            guna2ComboBox1.TextOffset = new Point(5, 0);
            guna2ComboBox1.SelectedIndexChanged += guna2ComboBox1_SelectedIndexChanged;
            // 
            // cbStatus
            // 
            cbStatus.BackColor = Color.Transparent;
            cbStatus.BorderColor = Color.FromArgb(108, 108, 108);
            cbStatus.BorderRadius = 10;
            cbStatus.Cursor = Cursors.Hand;
            cbStatus.CustomizableEdges = customizableEdges3;
            cbStatus.DrawMode = DrawMode.OwnerDrawFixed;
            cbStatus.DropDownStyle = ComboBoxStyle.DropDownList;
            cbStatus.FocusedColor = Color.FromArgb(232, 105, 21);
            cbStatus.FocusedState.BorderColor = Color.FromArgb(232, 105, 21);
            cbStatus.Font = new Font("Segoe UI Variable Small", 12F);
            cbStatus.ForeColor = Color.FromArgb(60, 60, 60);
            cbStatus.HoverState.BorderColor = Color.FromArgb(232, 105, 21);
            cbStatus.ItemHeight = 30;
            cbStatus.ItemsAppearance.ForeColor = Color.FromArgb(60, 60, 60);
            cbStatus.ItemsAppearance.SelectedForeColor = Color.FromArgb(26, 26, 26);
            cbStatus.Location = new Point(220, 2);
            cbStatus.Margin = new Padding(3, 2, 3, 2);
            cbStatus.Name = "cbStatus";
            cbStatus.ShadowDecoration.CustomizableEdges = customizableEdges4;
            cbStatus.Size = new Size(207, 36);
            cbStatus.TabIndex = 10130;
            cbStatus.TextOffset = new Point(5, 0);
            cbStatus.SelectedIndexChanged += cbStatus_SelectedIndexChanged;
            // 
            // tbSearch
            // 
            tbSearch.BorderColor = Color.FromArgb(108, 108, 108);
            tbSearch.BorderRadius = 10;
            tbSearch.Cursor = Cursors.Hand;
            tbSearch.CustomizableEdges = customizableEdges5;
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
            tbSearch.Location = new Point(5, 0);
            tbSearch.Margin = new Padding(5);
            tbSearch.Name = "tbSearch";
            tbSearch.PlaceholderForeColor = Color.FromArgb(60, 60, 60);
            tbSearch.PlaceholderText = "Search";
            tbSearch.SelectedText = "";
            tbSearch.ShadowDecoration.CustomizableEdges = customizableEdges6;
            tbSearch.Size = new Size(207, 27);
            tbSearch.TabIndex = 10129;
            tbSearch.TextChanged += tbSearch_TextChanged;
            // 
            // dgvDashboard
            // 
            dgvDashboard.AllowUserToAddRows = false;
            dgvDashboard.AllowUserToDeleteRows = false;
            dataGridViewCellStyle1.BackColor = Color.White;
            dataGridViewCellStyle1.Font = new Font("Segoe UI Variable Small", 10.8F);
            dataGridViewCellStyle1.ForeColor = Color.FromArgb(26, 26, 26);
            dataGridViewCellStyle1.SelectionBackColor = Color.FromArgb(248, 243, 238);
            dataGridViewCellStyle1.SelectionForeColor = Color.FromArgb(26, 26, 26);
            dgvDashboard.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            dgvDashboard.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.Single;
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = Color.White;
            dataGridViewCellStyle2.Font = new Font("Segoe UI Variable Small", 10.8F);
            dataGridViewCellStyle2.ForeColor = Color.FromArgb(26, 26, 26);
            dataGridViewCellStyle2.SelectionBackColor = Color.FromArgb(248, 243, 238);
            dataGridViewCellStyle2.SelectionForeColor = Color.FromArgb(26, 26, 26);
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.True;
            dgvDashboard.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            dgvDashboard.ColumnHeadersHeight = 40;
            dgvDashboard.Columns.AddRange(new DataGridViewColumn[] { dgvTripID, dgvRoute, dgvBus, dgvBusType, dgvDriver });
            dgvDashboard.Cursor = Cursors.Hand;
            dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = Color.White;
            dataGridViewCellStyle3.Font = new Font("Segoe UI Variable Small", 10.8F);
            dataGridViewCellStyle3.ForeColor = Color.FromArgb(26, 26, 26);
            dataGridViewCellStyle3.SelectionBackColor = Color.FromArgb(248, 243, 238);
            dataGridViewCellStyle3.SelectionForeColor = Color.FromArgb(26, 26, 26);
            dataGridViewCellStyle3.WrapMode = DataGridViewTriState.False;
            dgvDashboard.DefaultCellStyle = dataGridViewCellStyle3;
            dgvDashboard.EnableHeadersVisualStyles = true;
            dgvDashboard.GridColor = Color.FromArgb(108, 108, 108);
            dgvDashboard.Location = new Point(4, 38);
            dgvDashboard.Margin = new Padding(3, 2, 3, 2);
            dgvDashboard.Name = "dgvDashboard";
            dgvDashboard.ReadOnly = true;
            dgvDashboard.RowHeadersBorderStyle = DataGridViewHeaderBorderStyle.Single;
            dataGridViewCellStyle4.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle4.BackColor = Color.White;
            dataGridViewCellStyle4.Font = new Font("Segoe UI Variable Small", 10.8F);
            dataGridViewCellStyle4.ForeColor = Color.FromArgb(26, 26, 26);
            dataGridViewCellStyle4.SelectionBackColor = Color.FromArgb(248, 243, 238);
            dataGridViewCellStyle4.SelectionForeColor = Color.FromArgb(26, 26, 26);
            dataGridViewCellStyle4.WrapMode = DataGridViewTriState.True;
            dgvDashboard.RowHeadersDefaultCellStyle = dataGridViewCellStyle4;
            dgvDashboard.RowHeadersVisible = false;
            dgvDashboard.RowHeadersWidth = 55;
            dgvDashboard.RowTemplate.Height = 35;
            dgvDashboard.RowTemplate.Resizable = DataGridViewTriState.False;
            dgvDashboard.Size = new Size(1113, 375);
            dgvDashboard.TabIndex = 10118;
            dgvDashboard.ThemeStyle.AlternatingRowsStyle.BackColor = Color.White;
            dgvDashboard.ThemeStyle.AlternatingRowsStyle.Font = null;
            dgvDashboard.ThemeStyle.AlternatingRowsStyle.ForeColor = Color.Empty;
            dgvDashboard.ThemeStyle.AlternatingRowsStyle.SelectionBackColor = Color.Empty;
            dgvDashboard.ThemeStyle.AlternatingRowsStyle.SelectionForeColor = Color.Empty;
            dgvDashboard.ThemeStyle.BackColor = Color.White;
            dgvDashboard.ThemeStyle.GridColor = Color.FromArgb(108, 108, 108);
            dgvDashboard.ThemeStyle.HeaderStyle.BackColor = Color.SeaShell;
            dgvDashboard.ThemeStyle.HeaderStyle.BorderStyle = DataGridViewHeaderBorderStyle.Single;
            dgvDashboard.ThemeStyle.HeaderStyle.Font = new Font("Segoe UI", 9F);
            dgvDashboard.ThemeStyle.HeaderStyle.ForeColor = Color.White;
            dgvDashboard.ThemeStyle.HeaderStyle.HeaightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgvDashboard.ThemeStyle.HeaderStyle.Height = 40;
            dgvDashboard.ThemeStyle.ReadOnly = true;
            dgvDashboard.ThemeStyle.RowsStyle.BackColor = Color.White;
            dgvDashboard.ThemeStyle.RowsStyle.BorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgvDashboard.ThemeStyle.RowsStyle.Font = new Font("Segoe UI", 9F);
            dgvDashboard.ThemeStyle.RowsStyle.ForeColor = Color.FromArgb(128, 64, 0);
            dgvDashboard.ThemeStyle.RowsStyle.Height = 35;
            dgvDashboard.ThemeStyle.RowsStyle.SelectionBackColor = Color.FromArgb(255, 224, 192);
            dgvDashboard.ThemeStyle.RowsStyle.SelectionForeColor = Color.FromArgb(128, 64, 0);
            // 
            // dgvTripID
            // 
            dgvTripID.HeaderText = "Company";
            dgvTripID.MinimumWidth = 6;
            dgvTripID.Name = "dgvTripID";
            dgvTripID.ReadOnly = true;
            // 
            // dgvRoute
            // 
            dgvRoute.HeaderText = "Year";
            dgvRoute.MinimumWidth = 6;
            dgvRoute.Name = "dgvRoute";
            dgvRoute.ReadOnly = true;
            // 
            // dgvBus
            // 
            dgvBus.HeaderText = "Month";
            dgvBus.MinimumWidth = 6;
            dgvBus.Name = "dgvBus";
            dgvBus.ReadOnly = true;
            // 
            // dgvBusType
            // 
            dgvBusType.HeaderText = "Revenue";
            dgvBusType.MinimumWidth = 6;
            dgvBusType.Name = "dgvBusType";
            dgvBusType.ReadOnly = true;
            // 
            // dgvDriver
            // 
            dgvDriver.HeaderText = "Commission";
            dgvDriver.MinimumWidth = 6;
            dgvDriver.Name = "dgvDriver";
            dgvDriver.ReadOnly = true;
            // 
            // guna2Separator1
            // 
            guna2Separator1.FillColor = Color.FromArgb(108, 108, 108);
            guna2Separator1.Location = new Point(0, 208);
            guna2Separator1.Margin = new Padding(3, 2, 3, 2);
            guna2Separator1.Name = "guna2Separator1";
            guna2Separator1.Size = new Size(1142, 8);
            guna2Separator1.TabIndex = 10138;
            // 
            // refreshTimer
            // 
            refreshTimer.Enabled = true;
            refreshTimer.Interval = 10000;
            refreshTimer.Tick += refreshTimer_Tick;
            // 
            // flowLayoutPanel1
            // 
            flowLayoutPanel1.Location = new Point(15, 74);
            flowLayoutPanel1.Name = "flowLayoutPanel1";
            flowLayoutPanel1.Size = new Size(1112, 129);
            flowLayoutPanel1.TabIndex = 10139;
            // 
            // DashboardForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(1142, 591);
            Controls.Add(flowLayoutPanel1);
            Controls.Add(guna2Separator1);
            Controls.Add(guna2ShadowPanel5);
            Controls.Add(label1);
            FormBorderStyle = FormBorderStyle.None;
            Location = new Point(307, 144);
            Margin = new Padding(4);
            Name = "DashboardForm";
            Text = "DashboardForm";
            TransparencyKey = Color.White;
            Load += DashboardForm_Load;
            guna2ShadowPanel5.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvDashboard).EndInit();
            ResumeLayout(false);
            PerformLayout();

        }

        #endregion
        private System.Windows.Forms.Timer timer1;
        private Guna.UI2.WinForms.Guna2Elipse guna2Elipse1;
        private Label label1;
        private Guna.UI2.WinForms.Guna2ShadowPanel guna2ShadowPanel5;
        private Guna.UI2.WinForms.Guna2DataGridView dgvTrips;
        private Guna.UI2.WinForms.Guna2DataGridView dgvDashboard;
        private Guna.UI2.WinForms.Guna2ComboBox cbStatus;
        private Guna.UI2.WinForms.Guna2TextBox tbSearch;
        private Guna.UI2.WinForms.Guna2Separator guna2Separator1;
        private DataGridViewTextBoxColumn dgvTripID;
        private DataGridViewTextBoxColumn dgvRoute;
        private DataGridViewTextBoxColumn dgvBus;
        private DataGridViewTextBoxColumn dgvBusType;
        private DataGridViewTextBoxColumn dgvDriver;
        private Guna.UI2.WinForms.Guna2ComboBox guna2ComboBox1;
        private System.Windows.Forms.Timer refreshTimer;
        private FlowLayoutPanel flowLayoutPanel1;
    }
}