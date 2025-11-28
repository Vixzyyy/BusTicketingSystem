using Guna.UI2.WinForms;
using System;
using System.Drawing;
using System.Windows.Forms;
using UserInterfaceLayer.KioskApplication.Forms;
using UserInterfaceLayer.StaffApplication.AdminForms;

namespace UserInterfaceLayer.StaffApplication.Forms
{
    public partial class BaseDashboardForm : Form
    {
        private const int CollapsedButtonWidth = 70;
        private const int ExpandedButtonWidth = 300;
        private const int CollapsedButtonX = 52;
        private const int ExpandedButtonX = 30;
        private const int ButtonHeight = 70;

        private Guna2Button selectedButton = null;

        public BaseDashboardForm()
        {
            InitializeComponent();

            sidebarTimer.Interval = 10;
            sidebarTimer.Tick += SidebarTimer_Tick;

            btnRoutes.Click += Btn_Click;
            btnTrips.Click += Btn_Click;
            btnReservations.Click += Btn_Click;
            btnDashboard.Click += Btn_Click;
            btnCashier.Click += Btn_Click;

            InitializeButtonsAppearance();
        }

        private void InitializeButtonsAppearance()
        {
            foreach (Control c in guna2Panel1.Controls)
            {
                if (c is Guna2Button btn)
                {
                    btn.Tag = btn.Text;
                    btn.ButtonMode = Guna.UI2.WinForms.Enums.ButtonMode.RadioButton;
                    btn.Checked = false;
                    btn.Width = CollapsedButtonWidth;
                    btn.Height = ButtonHeight;
                    btn.Location = new Point(CollapsedButtonX, btn.Location.Y);
                    btn.FillColor = Color.Transparent;
                    btn.Text = "";
                }
            }
        }

        private void SidebarTimer_Tick(object sender, EventArgs e)
        {
            bool allAnimationsDone = true;

            foreach (Control c in guna2Panel1.Controls)
            {
                if (c is Guna2Button btn)
                {
                    bool isSelected = (btn == selectedButton);
                    int targetWidth = isSelected ? ExpandedButtonWidth : CollapsedButtonWidth;
                    int targetX = isSelected ? ExpandedButtonX : CollapsedButtonX;

                    if (btn.Width != targetWidth)
                    {
                        allAnimationsDone = false;
                        btn.Width += isSelected ? 15 : -15;
                        btn.Width = Math.Max(Math.Min(btn.Width, targetWidth), CollapsedButtonWidth);
                    }

                    if (btn.Location.X != targetX)
                        btn.Location = new Point(targetX, btn.Location.Y);
                }
            }

            if (allAnimationsDone)
                sidebarTimer.Stop();
        }

        private void SelectButton(Guna2Button btn)
        {
            if (selectedButton != null && selectedButton != btn)
            {
                selectedButton.Checked = false;
                selectedButton.Text = "";
            }

            selectedButton = btn;
            selectedButton.Checked = true;
            selectedButton.Text = selectedButton.Tag.ToString();
            sidebarTimer.Start();
        }

        private void OpenChildForm(Form childForm)
        {
            mainPanel.Controls.Clear();
            childForm.TopLevel = false;
            childForm.FormBorderStyle = FormBorderStyle.None;
            childForm.Dock = DockStyle.Fill;
            mainPanel.Controls.Add(childForm);
            childForm.Show();
        }

        private void Btn_Click(object sender, EventArgs e)
        {
            var clickedBtn = (Guna2Button)sender;

            if (!clickedBtn.Enabled)
            {
                MessageBox.Show("You’re not authorized to access this section.", "Access Denied");
                return;
            }

            SelectButton(clickedBtn);

            if (clickedBtn == btnRoutes)
                OpenChildForm(new TicketsForm());
            else if (clickedBtn == btnTrips)
                OpenChildForm(new TripsForm());
            else if (clickedBtn == btnReservations)
                OpenChildForm(new ReservationsForm());
            else if (clickedBtn == btnDashboard)
                OpenChildForm(new DashboardForm());
            else if (clickedBtn == btnCashier)
                OpenChildForm(new PaymentsForm());
        }

        private void label2_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show(
                "Are you sure you want to logout?",
                "Logout Confirmation",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question) == DialogResult.Yes)
            {
                new StaffLoginForm().Show();
                Hide();
            }
        }

        private void BaseDashboardForm_Load_1(object sender, EventArgs e)
        {

            this.WindowState = FormWindowState.Normal;
            this.Size = Screen.PrimaryScreen.WorkingArea.Size;
            this.Location = Screen.PrimaryScreen.WorkingArea.Location;

            string role = StaffLoginForm.LoggedInRole?.ToLower() ?? "";

            DisableAllButtons();

            switch (role)
            {
                case "admin":
                    EnableAllButtons();
                    OpenChildForm(new DashboardForm());
                    SelectButton(btnDashboard);
                    break;

                case "cashier":
                    btnCashier.Enabled = true;
                    OpenChildForm(new PaymentsForm());
                    SelectButton(btnCashier);
                    break;

                default:
                    MessageBox.Show("Unknown role detected.", "Error");
                    break;
            }
        }

        private void DisableAllButtons()
        {
            btnRoutes.Enabled = false;
            btnTrips.Enabled = false;
            btnReservations.Enabled = false;
            btnDashboard.Enabled = false;
            btnCashier.Enabled = false;
        }

        private void EnableAllButtons()
        {
            foreach (Control c in guna2Panel1.Controls)
                if (c is Guna2Button btn)
                    btn.Enabled = true;
        }

        private void RestrictedButton_Click(object sender, EventArgs e)
        {
            var btn = sender as Guna2Button;
            if (!btn.Enabled)
                MessageBox.Show("You’re not authorized to access this section.", "Access Denied");
        }

        private void mainPanel_Paint(object sender, PaintEventArgs e) { }

        private void sidebarTimer_Tick_1(object sender, EventArgs e) { }

        private void timer1_Tick(object sender, EventArgs e)
        {
            lblDateTime.Text = DateTime.Now.ToString("MMMM dd, yyyy");
            lblTime.Text = DateTime.Now.ToString("HH:mm:ss");
        }

        private void lblTime_Click(object sender, EventArgs e)
        {

        }

        private void mainPanel_Paint_1(object sender, PaintEventArgs e)
        {

        }

        private void guna2GradientPanel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void guna2Panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void guna2CirclePictureBox1_Click(object sender, EventArgs e)
        {
            if (StaffLoginForm.LoggedInRole?.ToLower() == "admin")
            {
                using (var add = new AddStaff())
                {
                    add.StartPosition = FormStartPosition.CenterParent;

                    var result = add.ShowDialog(this);

                    if (result == DialogResult.OK)
                    {
                        this.Close();
                    }
                }
            }
            else
            {
                MessageBox.Show("You’re not authorized to access this section.", "Access Denied");
            }
        }
    }
}
