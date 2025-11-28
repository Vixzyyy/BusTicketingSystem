using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using UserInterfaceLayer.KioskApplication.Forms;

namespace UserInterfaceLayer.StaffApplication.AdminForms
{
    public partial class EnterReservationId : Form
    {
        public EnterReservationId()
        {
            InitializeComponent();
        }

        private void label6_Click(object sender, EventArgs e)
        {

        }

        private void btnConfirm_Click(object sender, EventArgs e)
        {
           
        }

        private void guna2TextBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void guna2Button1_Click(object sender, EventArgs e)
        {
            string resID = guna2TextBox2.Text?.Trim();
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
            this.DialogResult = DialogResult.OK;
            this.Close();
        }
    }
}
