namespace UserInterfaceLayer.StaffApplication.Forms
{
    partial class TicketsForm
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
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges7 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges8 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(TicketsForm));
            guna2Elipse1 = new Guna.UI2.WinForms.Guna2Elipse(components);
            guna2Panel1 = new Guna.UI2.WinForms.Guna2Panel();
            dgvDate = new Guna.UI2.WinForms.Guna2DateTimePicker();
            dgvRoutes = new Guna.UI2.WinForms.Guna2DataGridView();
            btnAdd = new Guna.UI2.WinForms.Guna2Button();
            tbSearch = new Guna.UI2.WinForms.Guna2TextBox();
            label1 = new Label();
            dgvRouteID = new DataGridViewTextBoxColumn();
            dgvRouteName = new DataGridViewTextBoxColumn();
            dgvDescription = new DataGridViewTextBoxColumn();
            dgvStops = new DataGridViewTextBoxColumn();
            dgvIsActive = new DataGridViewTextBoxColumn();
            dgvEdit = new DataGridViewImageColumn();
            guna2Panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvRoutes).BeginInit();
            SuspendLayout();
            // 
            // guna2Elipse1
            // 
            guna2Elipse1.BorderRadius = 30;
            guna2Elipse1.TargetControl = this;
            // 
            // guna2Panel1
            // 
            guna2Panel1.Controls.Add(dgvDate);
            guna2Panel1.Controls.Add(dgvRoutes);
            guna2Panel1.Controls.Add(btnAdd);
            guna2Panel1.Controls.Add(tbSearch);
            guna2Panel1.CustomizableEdges = customizableEdges7;
            guna2Panel1.Location = new Point(-2, 93);
            guna2Panel1.Margin = new Padding(3, 4, 3, 4);
            guna2Panel1.Name = "guna2Panel1";
            guna2Panel1.ShadowDecoration.CustomizableEdges = customizableEdges8;
            guna2Panel1.Size = new Size(1307, 867);
            guna2Panel1.TabIndex = 10127;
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
            dgvDate.ValueChanged += dgvDate_ValueChanged;
            // 
            // dgvRoutes
            // 
            dgvRoutes.AllowUserToAddRows = false;
            dgvRoutes.AllowUserToDeleteRows = false;
            dataGridViewCellStyle1.BackColor = Color.White;
            dataGridViewCellStyle1.Font = new Font("Segoe UI Variable Small", 10.8F);
            dataGridViewCellStyle1.ForeColor = Color.FromArgb(26, 26, 26);
            dataGridViewCellStyle1.SelectionBackColor = Color.FromArgb(248, 243, 238);
            dataGridViewCellStyle1.SelectionForeColor = Color.FromArgb(26, 26, 26);
            dgvRoutes.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            dgvRoutes.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.Single;
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = Color.White;
            dataGridViewCellStyle2.Font = new Font("Segoe UI Variable Small", 10.8F);
            dataGridViewCellStyle2.ForeColor = Color.FromArgb(26, 26, 26);
            dataGridViewCellStyle2.SelectionBackColor = Color.FromArgb(248, 243, 238);
            dataGridViewCellStyle2.SelectionForeColor = Color.FromArgb(26, 26, 26);
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.True;
            dgvRoutes.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            dgvRoutes.ColumnHeadersHeight = 40;
            dgvRoutes.Columns.AddRange(new DataGridViewColumn[] { dgvRouteID, dgvRouteName, dgvDescription, dgvStops, dgvIsActive, dgvEdit });
            dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = Color.White;
            dataGridViewCellStyle3.Font = new Font("Segoe UI Variable Small", 10.8F);
            dataGridViewCellStyle3.ForeColor = Color.FromArgb(26, 26, 26);
            dataGridViewCellStyle3.SelectionBackColor = Color.FromArgb(248, 243, 238);
            dataGridViewCellStyle3.SelectionForeColor = Color.FromArgb(26, 26, 26);
            dataGridViewCellStyle3.WrapMode = DataGridViewTriState.False;
            dgvRoutes.DefaultCellStyle = dataGridViewCellStyle3;
            dgvRoutes.EnableHeadersVisualStyles = true;
            dgvRoutes.GridColor = Color.FromArgb(108, 108, 108);
            dgvRoutes.Location = new Point(14, 57);
            dgvRoutes.Name = "dgvRoutes";
            dgvRoutes.ReadOnly = true;
            dgvRoutes.RowHeadersBorderStyle = DataGridViewHeaderBorderStyle.Single;
            dataGridViewCellStyle4.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle4.BackColor = Color.White;
            dataGridViewCellStyle4.Font = new Font("Segoe UI Variable Small", 10.8F);
            dataGridViewCellStyle4.ForeColor = Color.FromArgb(26, 26, 26);
            dataGridViewCellStyle4.SelectionBackColor = Color.FromArgb(248, 243, 238);
            dataGridViewCellStyle4.SelectionForeColor = Color.FromArgb(26, 26, 26);
            dataGridViewCellStyle4.WrapMode = DataGridViewTriState.True;
            dgvRoutes.RowHeadersDefaultCellStyle = dataGridViewCellStyle4;
            dgvRoutes.RowHeadersVisible = false;
            dgvRoutes.RowHeadersWidth = 51;
            dgvRoutes.Size = new Size(1279, 707);
            dgvRoutes.TabIndex = 10117;
            dgvRoutes.ThemeStyle.AlternatingRowsStyle.BackColor = Color.White;
            dgvRoutes.ThemeStyle.AlternatingRowsStyle.Font = null;
            dgvRoutes.ThemeStyle.AlternatingRowsStyle.ForeColor = Color.Empty;
            dgvRoutes.ThemeStyle.AlternatingRowsStyle.SelectionBackColor = Color.Empty;
            dgvRoutes.ThemeStyle.AlternatingRowsStyle.SelectionForeColor = Color.Empty;
            dgvRoutes.ThemeStyle.BackColor = Color.White;
            dgvRoutes.ThemeStyle.GridColor = Color.FromArgb(108, 108, 108);
            dgvRoutes.ThemeStyle.HeaderStyle.BackColor = Color.SeaShell;
            dgvRoutes.ThemeStyle.HeaderStyle.BorderStyle = DataGridViewHeaderBorderStyle.Single;
            dgvRoutes.ThemeStyle.HeaderStyle.Font = new Font("Segoe UI", 9F);
            dgvRoutes.ThemeStyle.HeaderStyle.ForeColor = Color.White;
            dgvRoutes.ThemeStyle.HeaderStyle.HeaightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgvRoutes.ThemeStyle.HeaderStyle.Height = 40;
            dgvRoutes.ThemeStyle.ReadOnly = true;
            dgvRoutes.ThemeStyle.RowsStyle.BackColor = Color.White;
            dgvRoutes.ThemeStyle.RowsStyle.BorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgvRoutes.ThemeStyle.RowsStyle.Font = new Font("Segoe UI", 9F);
            dgvRoutes.ThemeStyle.RowsStyle.ForeColor = Color.FromArgb(128, 64, 0);
            dgvRoutes.ThemeStyle.RowsStyle.Height = 29;
            dgvRoutes.ThemeStyle.RowsStyle.SelectionBackColor = Color.FromArgb(255, 224, 192);
            dgvRoutes.ThemeStyle.RowsStyle.SelectionForeColor = Color.FromArgb(128, 64, 0);
            dgvRoutes.CellContentClick += dgvRoutes_CellContentClick_1;
            // 
            // btnAdd
            // 
            btnAdd.BackColor = Color.Transparent;
            btnAdd.BorderColor = Color.FromArgb(214, 92, 0);
            btnAdd.BorderRadius = 10;
            btnAdd.BorderThickness = 1;
            btnAdd.Cursor = Cursors.Hand;
            btnAdd.CustomizableEdges = customizableEdges3;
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
            btnAdd.Location = new Point(1102, 11);
            btnAdd.Name = "btnAdd";
            btnAdd.PressedColor = Color.FromArgb(201, 85, 0);
            btnAdd.PressedDepth = 0;
            btnAdd.ShadowDecoration.BorderRadius = 10;
            btnAdd.ShadowDecoration.Color = Color.FromArgb(0, 0, 0, 2);
            btnAdd.ShadowDecoration.CustomizableEdges = customizableEdges4;
            btnAdd.ShadowDecoration.Depth = 5;
            btnAdd.ShadowDecoration.Enabled = true;
            btnAdd.Size = new Size(181, 36);
            btnAdd.TabIndex = 10121;
            btnAdd.Text = "Add Route";
            btnAdd.Click += btnAdd_Click;
            // 
            // tbSearch
            // 
            tbSearch.BorderColor = Color.FromArgb(108, 108, 108);
            tbSearch.BorderRadius = 10;
            tbSearch.CustomizableEdges = customizableEdges5;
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
            tbSearch.ShadowDecoration.CustomizableEdges = customizableEdges6;
            tbSearch.Size = new Size(237, 36);
            tbSearch.TabIndex = 10120;
            tbSearch.TextChanged += tbSearch_TextChanged;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI Variable Display", 36F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.FromArgb(26, 26, 26);
            label1.Location = new Point(11, 9);
            label1.Name = "label1";
            label1.Size = new Size(229, 80);
            label1.TabIndex = 10125;
            label1.Text = "Routes";
            // 
            // dgvRouteID
            // 
            dgvRouteID.HeaderText = "Route ID";
            dgvRouteID.MinimumWidth = 6;
            dgvRouteID.Name = "dgvRouteID";
            dgvRouteID.ReadOnly = true;
            // 
            // dgvRouteName
            // 
            dgvRouteName.HeaderText = "Origin";
            dgvRouteName.MinimumWidth = 6;
            dgvRouteName.Name = "dgvRouteName";
            dgvRouteName.ReadOnly = true;
            // 
            // dgvDescription
            // 
            dgvDescription.HeaderText = "Destination";
            dgvDescription.MinimumWidth = 6;
            dgvDescription.Name = "dgvDescription";
            dgvDescription.ReadOnly = true;
            // 
            // dgvStops
            // 
            dgvStops.HeaderText = "Travel time";
            dgvStops.MinimumWidth = 6;
            dgvStops.Name = "dgvStops";
            dgvStops.ReadOnly = true;
            // 
            // dgvIsActive
            // 
            dgvIsActive.HeaderText = "Is Active";
            dgvIsActive.MinimumWidth = 6;
            dgvIsActive.Name = "dgvIsActive";
            dgvIsActive.ReadOnly = true;
            // 
            // dgvEdit
            // 
            dgvEdit.FillWeight = 60F;
            dgvEdit.HeaderText = "Edit";
            dgvEdit.Image = (Image)resources.GetObject("dgvEdit.Image");
            dgvEdit.ImageLayout = DataGridViewImageCellLayout.Zoom;
            dgvEdit.MinimumWidth = 6;
            dgvEdit.Name = "dgvEdit";
            dgvEdit.ReadOnly = true;
            // 
            // TicketsForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(1305, 788);
            Controls.Add(guna2Panel1);
            Controls.Add(label1);
            FormBorderStyle = FormBorderStyle.None;
            Margin = new Padding(5);
            Name = "TicketsForm";
            Text = "TicketsForm";
            Load += TicketsForm_Load;
            guna2Panel1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvRoutes).EndInit();
            ResumeLayout(false);
            PerformLayout();

        }

        #endregion
        private Guna.UI2.WinForms.Guna2Elipse guna2Elipse1;
        private Guna.UI2.WinForms.Guna2Panel guna2Panel1;
        private Guna.UI2.WinForms.Guna2DateTimePicker dgvDate;
        private Guna.UI2.WinForms.Guna2DataGridView dgvRoutes;
        private Guna.UI2.WinForms.Guna2Button btnAdd;
        private Guna.UI2.WinForms.Guna2TextBox tbSearch;
        private Label label1;
        private DataGridViewTextBoxColumn dgvRouteID;
        private DataGridViewTextBoxColumn dgvRouteName;
        private DataGridViewTextBoxColumn dgvDescription;
        private DataGridViewTextBoxColumn dgvStops;
        private DataGridViewTextBoxColumn dgvIsActive;
        private DataGridViewImageColumn dgvEdit;
    }
}