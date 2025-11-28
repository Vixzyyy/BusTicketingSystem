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
    public partial class CompanyCard : UserControl
    {
        private string _companyName = string.Empty;
        private string _totalSales = string.Empty;

        public CompanyCard()
        {
            InitializeComponent();
        }

        [Browsable(true)]
        [Category("Data")]
        [Description("The company name to display")]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string CompanyName
        {
            get => _companyName;
            set
            {
                _companyName = value;
                if (lblCompanyName != null)
                {
                    lblCompanyName.Text = value;
                }
            }
        }

        [Browsable(true)]
        [Category("Data")]
        [Description("The total sales to display")]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string TotalSales
        {
            get => _totalSales;
            set
            {
                _totalSales = value;
                if (lblTotalSales != null)
                {
                    lblTotalSales.Text = value;
                }
            }
        }

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);

            if (lblCompanyName != null && !string.IsNullOrEmpty(_companyName))
            {
                lblCompanyName.Text = _companyName;
            }

            if (lblTotalSales != null && !string.IsNullOrEmpty(_totalSales))
            {
                lblTotalSales.Text = _totalSales;
            }
        }
    }
}