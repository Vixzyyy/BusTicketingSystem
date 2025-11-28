using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using UserInterfaceLayer.StaffApplication.Forms;


namespace UserInterfaceLayer.KioskApplication.Forms
{
    public partial class LandingForm : Form
    {
        private readonly Dictionary<Control, Point> originalLocations = new Dictionary<Control, Point>();
        private readonly Dictionary<Control, int> targetOffsets = new Dictionary<Control, int>();

        private double animationAngle = 0;
        private const int HoverAmount = -6;
        public LandingForm()
        {
            InitializeComponent();
            InitializaHoverAnimation();


        }

        private void InitializaHoverAnimation()
        {
            AddHoverAnimation(btnReserveTrip);
        }

        private void AddHoverAnimation(Control control)
        {
            if (!originalLocations.ContainsKey(control))
            {
                originalLocations[control] = control.Location;
                targetOffsets[control] = 0;
            }
            control.MouseEnter += async (s, e) => await AnimateControlAsync(control, HoverAmount);
            control.MouseLeave += async (s, e) => await AnimateControlAsync(control, 0);
        }

        private async Task AnimateControlAsync(Control control, int targetOffset)
        {
            if (!originalLocations.ContainsKey(control)) return;

            Point originalLocation = originalLocations[control];
            int startOffset = control.Location.Y - originalLocation.Y;
            int distance = targetOffset - startOffset;

            if (distance == 0) return;

            targetOffsets[control] = targetOffset;

            int steps = 10;
            int delay = 10;

            for (int i = 1; i <= steps; i++)
            {
                if (targetOffsets[control] != targetOffset) return;

                double progress = (double)i / steps;
                double eased = 1 - Math.Pow(1 - progress, 3);

                int newOffset = startOffset + (int)(distance * eased);
                control.Location = new Point(originalLocation.X, originalLocation.Y + newOffset);

                await Task.Delay(delay);
            }
            if (targetOffsets[control] == targetOffset)
            {
                control.Location = new Point(originalLocation.X, originalLocation.Y + targetOffset);
            }
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            lblDateTime.Text = DateTime.Now.ToString("MMMM dd, yyyy    |    HH:mm:ss");
        }

        private void guna2Button1_Click(object sender, EventArgs e)
        {
            KioskBaseForm kiosk = new KioskBaseForm(new SelectTripForm());
            kiosk.Show();

            this.Hide();
        }

        private void lblDateTime_Click(object sender, EventArgs e)
        {

        }

        private void label5_Click(object sender, EventArgs e)
        {

        }

        private void guna2GradientPanel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void LandingForm_Load(object sender, EventArgs e)
        {
            this.WindowState = FormWindowState.Normal;
            this.Size = Screen.PrimaryScreen.WorkingArea.Size;
            this.Location = Screen.PrimaryScreen.WorkingArea.Location;

        }
    }
}

