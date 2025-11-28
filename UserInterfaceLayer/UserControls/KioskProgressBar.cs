using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace UserInterfaceLayer.UserControls
{
    public partial class KioskProgressBar : UserControl
    {
        public enum ProgressStep
        {
            SelectTrip = 0,
            SelectSeats = 1,
            PassengerDetails = 2,
            ConfirmPayment = 3
        }

        private ProgressStep currentStep = ProgressStep.SelectTrip;

        private readonly Color ActiveFillColor = Color.FromArgb(197, 85, 15);
        private readonly Color ActiveForeColor = Color.White;
        private readonly Color DisabledFillColor = Color.White;
        private readonly Color DisabledForeColor = Color.FromArgb(229, 231, 235);
        private readonly Font ActiveFont = new Font("Segoe UI Variable Small", 12F, FontStyle.Bold);
        private readonly Font DisabledFont = new Font("Segoe UI Variable Small", 12F, FontStyle.Regular);

        public event EventHandler<ProgressStep> StepNavigationRequested;

        public KioskProgressBar()
        {
            InitializeComponent();
            AttachButtonHandlers();
        }

        private void AttachButtonHandlers()
        {
            btnSelectTrip.Click += (s, e) => OnNavigationRequested(ProgressStep.SelectTrip);
            btnSelectSeats.Click += (s, e) => OnNavigationRequested(ProgressStep.SelectSeats);
            btnPassDetails.Click += (s, e) => OnNavigationRequested(ProgressStep.PassengerDetails);
            btnConfirmPayment.Click += (s, e) => OnNavigationRequested(ProgressStep.ConfirmPayment);
        }

        private void OnNavigationRequested(ProgressStep requestedStep)
        {
            StepNavigationRequested?.Invoke(this, requestedStep);
        }

        public void SetCurrentStep(ProgressStep step)
        {
            currentStep = step;
            UpdateButtonStates();
        }

        private void UpdateButtonStates()
        {
            UpdateButton(btnSelectTrip, ProgressStep.SelectTrip);
            UpdateButton(btnSelectSeats, ProgressStep.SelectSeats);
            UpdateButton(btnPassDetails, ProgressStep.PassengerDetails);
            UpdateButton(btnConfirmPayment, ProgressStep.ConfirmPayment);
        }

        private void UpdateButton(Guna.UI2.WinForms.Guna2Button button, ProgressStep buttonStep)
        {
            bool isCurrent = currentStep == buttonStep;
            bool isAccessible = currentStep >= buttonStep;

            if (isCurrent)
            {
                SetButtonActive(button);
            }
            else if (isAccessible)
            {
                SetButtonAccessible(button);
            }
            else
            {
                SetButtonDisabled(button);
            }
        }

        private void SetButtonActive(Guna.UI2.WinForms.Guna2Button btn)
        {
            btn.Enabled = true;
            btn.FillColor = ActiveFillColor;
            btn.ForeColor = ActiveForeColor;
            btn.Font = ActiveFont;
        }

        private void SetButtonAccessible(Guna.UI2.WinForms.Guna2Button btn)
        {
            btn.Enabled = true;
            btn.FillColor = Color.FromArgb(197, 85, 15);
            btn.ForeColor = Color.White;
            btn.Font = DisabledFont;
        }

        private void SetButtonDisabled(Guna.UI2.WinForms.Guna2Button btn)
        {
            btn.Enabled = false;
            btn.FillColor = DisabledFillColor;
            btn.ForeColor = DisabledForeColor;
            btn.Font = DisabledFont;
        }

        private void KioskProgressBar_Load(object sender, EventArgs e)
        {
            UpdateButtonStates();
        }

        private void btnBack_Click(object sender, EventArgs e)
        {

        }
    }
}
