using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using Application.Services;
using DatabaseRelated.Repositories;
using Guna.UI2.WinForms;
using UserInterfaceLayer.KioskApplication.Forms;
using UserInterfaceLayer.UserControls;
using Domain.Entities;

namespace UserInterfaceLayer.StaffApplication.AdminForms
{
    public partial class PaymentsForm : Form
    {
        private List<TripDetails> currentTrips;

        public PaymentsForm()
        {
            InitializeComponent();
        }

        private void PaymentsForm_Load(object sender, EventArgs e)
        {

        }

        private void guna2Button3_Click(object sender, EventArgs e)
        {
            string resID = tbInputResID.Text?.Trim();
            if (string.IsNullOrWhiteSpace(resID))
            {
                MessageBox.Show(
                    "Please enter a Reservation ID.",
                    "Missing Information",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
                return;
            }

            Guna2GradientPanel guna2GradientPanel1 = this.Controls.Find("guna2GradientPanel1", true).FirstOrDefault() as Guna2GradientPanel;

            try
            {
                if (guna2GradientPanel1 != null)
                {
                    guna2GradientPanel1.Controls.Clear();
                    int id = int.Parse(tbInputResID.Text.Trim());
                    tabVerify1 verifyForm = new tabVerify1(id);
                    verifyForm.TopLevel = false;
                    verifyForm.FormBorderStyle = FormBorderStyle.None;
                    verifyForm.Dock = DockStyle.Fill;

                    guna2GradientPanel1.Controls.Add(verifyForm);
                    verifyForm.Show();
                }
            }
            catch (Exception ee)
            {

                MessageBox.Show(ee.Message);
                return;
            }
        }

        public void LoadPaymentMainView()
        {
            guna2GradientPanel1.Controls.Clear();

            PaymentsForm refreshed = new PaymentsForm();

            refreshed.TopLevel = false;
            refreshed.FormBorderStyle = FormBorderStyle.None;
            refreshed.Dock = DockStyle.Fill;

            var parent = this.Parent;
            if (parent is Panel panel)
            {
                panel.Controls.Clear();
                panel.Controls.Add(refreshed);
            }

            refreshed.Show();
        }

    }
}