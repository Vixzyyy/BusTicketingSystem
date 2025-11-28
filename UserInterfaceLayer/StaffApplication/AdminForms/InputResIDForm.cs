using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using UserInterfaceLayer.StaffApplication.AdminForms;

namespace UserInterfaceLayer.KioskApplication.Forms
{
    public partial class InputResIDForm : Form
    {
       
        public InputResIDForm()
        {
            InitializeComponent();

        }

        protected KioskBaseForm GetKioskBaseForm()
        {
            Control current = this;

            while (current != null)
            {
                if (current is KioskBaseForm baseForm)
                    return baseForm;

                current = current.Parent;
            }

            return null;
        }

        private void pnlCheckRes_Paint(object sender, PaintEventArgs e) { }
        private void InputResIDForm_Load(object sender, EventArgs e) { }

        private void btnConfirm_Click_1(object sender, EventArgs e)
        {
            Panel hostPanel = this.Parent as Panel;
            if (hostPanel == null)
            {
                MessageBox.Show("Host panel not found.");
                return;
            }
            hostPanel.Controls.Clear();

            //AddPassenger addPassengerForm = new AddPassenger();
            //addPassengerForm.TopLevel = false;
            //addPassengerForm.FormBorderStyle = FormBorderStyle.None;
            //addPassengerForm.Dock = DockStyle.Fill;

            //hostPanel.Controls.Add(addPassengerForm);
            //addPassengerForm.Show();

            this.Dispose();
        }
    }
}
