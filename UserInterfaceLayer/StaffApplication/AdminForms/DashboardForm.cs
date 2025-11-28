using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using MySql.Data.MySqlClient;
using UserInterfaceLayer.StaffApplication.AdminForms;
using UserInterfaceLayer.StaffApplication.Helpers;
using UserInterfaceLayer.UserControls;

namespace UserInterfaceLayer.StaffApplication.Forms
{
    public partial class DashboardForm : Form
    {
        private readonly Dictionary<Control, int> hoverOffsets = new Dictionary<Control, int>();
        private System.Windows.Forms.Timer autoScrollTimer;
        private bool isScrolling = true;

        private const int HoverAmount = -6;
        private const int ScrollSpeed = 2;

        public DashboardForm()
        {
            InitializeComponent();
            LoadComboBoxes();
            InitializeFlowLayoutPanel();
        }

        private void InitializeFlowLayoutPanel()
        {
            flowLayoutPanel1.AutoScroll = false;
            flowLayoutPanel1.WrapContents = false;
            flowLayoutPanel1.FlowDirection = FlowDirection.LeftToRight;

            flowLayoutPanel1.MouseEnter += (s, e) => isScrolling = false;
            flowLayoutPanel1.MouseLeave += (s, e) => isScrolling = true;
        }

        private void InitializeAutoScroll()
        {
            if (autoScrollTimer != null)
            {
                autoScrollTimer.Stop();
                autoScrollTimer.Dispose();
            }

            autoScrollTimer = new System.Windows.Forms.Timer
            {
                Interval = 30,
                Enabled = true
            };
            autoScrollTimer.Tick += AutoScrollTimer_Tick;
            autoScrollTimer.Start();
        }

        private void AutoScrollTimer_Tick(object sender, EventArgs e)
        {
            if (!isScrolling || flowLayoutPanel1.Controls.Count == 0)
                return;

            flowLayoutPanel1.SuspendLayout();

            foreach (Control card in flowLayoutPanel1.Controls)
            {
                int hoverOffset = hoverOffsets.ContainsKey(card) ? hoverOffsets[card] : 0;

                card.Left -= ScrollSpeed;

                card.Top = 10 + hoverOffset;

                if (card.Right < 0)
                {
                    int maxRight = 0;
                    foreach (Control c in flowLayoutPanel1.Controls)
                    {
                        if (c != card && c.Right > maxRight)
                        {
                            maxRight = c.Right;
                        }
                    }
                    card.Left = maxRight + 10;
                }
            }

            flowLayoutPanel1.ResumeLayout(false);
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
        }

        private void DashboardForm_Load(object sender, EventArgs e)
        {
            DataGridHelper.ApplyDefaultStyle(dgvDashboard);
            DataGridHelper.SetReadOnlyExceptButtons(dgvDashboard);
            dgvDashboard.CellContentClick += DataGridHelper.HandleCellClick;

            int defaultYear = DateTime.Now.Year;
            int defaultMonth = DateTime.Now.Month;

            cbStatus.SelectedItem = defaultYear.ToString();
            guna2ComboBox1.SelectedItem = defaultMonth.ToString();

            LoadCompanyRevenue(defaultYear, defaultMonth);
            LoadDynamicCompanyCards();
        }

        private void LoadDynamicCompanyCards()
        {
            try
            {
               
                if (autoScrollTimer != null)
                {
                    autoScrollTimer.Stop();
                }

                flowLayoutPanel1.SuspendLayout();
                flowLayoutPanel1.Controls.Clear();
                hoverOffsets.Clear();

                var db = DatabaseRelated.Connection.DatabaseConnection.Instance;
                using (MySqlConnection conn = db.GetConnection())
                {
                    conn.Open();

                    string query = @"
                        SELECT 
                            bc.company_id,
                            bc.company_name,
                            COALESCE(SUM(p.amount), 0) AS total_sales
                        FROM bus_company bc
                        LEFT JOIN buses b ON bc.company_id = b.company_id
                        LEFT JOIN trips t ON b.bus_id = t.bus_id
                        LEFT JOIN reservations r ON t.trip_id = r.trip_id
                        LEFT JOIN payments p ON r.reservation_id = p.reservation_id
                        GROUP BY bc.company_id, bc.company_name
                        ORDER BY bc.company_name;
                    ";

                    using (MySqlCommand cmd = new MySqlCommand(query, conn))
                    using (MySqlDataReader reader = cmd.ExecuteReader())
                    {
                        List<CompanyCard> cards = new List<CompanyCard>();

                        while (reader.Read())
                        {
                            string companyName = reader["company_name"].ToString();
                            decimal totalSales = Convert.ToDecimal(reader["total_sales"]);

                            CompanyCard card = new CompanyCard
                            {
                                CompanyName = companyName,
                                TotalSales = $"₱{totalSales:N2}",
                                Margin = new Padding(10), 
                                Top = 10
                            };

                            AddSimpleHoverEffect(card);

                            card.MouseEnter += (s, e) => isScrolling = false;
                            card.MouseLeave += (s, e) => isScrolling = true;

                            cards.Add(card);
                        }

                       
                        foreach (var card in cards)
                        {
                            flowLayoutPanel1.Controls.Add(card);
                        }

                        int duplicateCount = Math.Max(2, cards.Count);
                        for (int repeat = 0; repeat < duplicateCount; repeat++)
                        {
                            foreach (var originalCard in cards)
                            {
                                CompanyCard duplicateCard = new CompanyCard
                                {
                                    CompanyName = originalCard.CompanyName,
                                    TotalSales = originalCard.TotalSales,
                                    Margin = new Padding(10), 
                                    Top = 10
                                };

                                AddSimpleHoverEffect(duplicateCard);
                                duplicateCard.MouseEnter += (s, e) => isScrolling = false;
                                duplicateCard.MouseLeave += (s, e) => isScrolling = true;

                                flowLayoutPanel1.Controls.Add(duplicateCard);
                            }
                        }

                       
                        int xPosition = 10;
                        foreach (Control card in flowLayoutPanel1.Controls)
                        {
                            card.Left = xPosition;
                            xPosition += card.Width + 10;
                        }
                    }
                }

                flowLayoutPanel1.ResumeLayout(true);

                
                InitializeAutoScroll();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading company cards: " + ex.Message);
            }
        }

        private void AddSimpleHoverEffect(Control control)
        {
            // Initialize hover offset to 0
            hoverOffsets[control] = 0;

            control.MouseEnter += (s, e) =>
            {
                // Set hover offset (will be applied by the timer)
                hoverOffsets[control] = HoverAmount;
            };

            control.MouseLeave += (s, e) =>
            {
                // Reset hover offset
                hoverOffsets[control] = 0;
            };
        }

        private void guna2ShadowPanel2_Paint(object sender, PaintEventArgs e)
        {
        }

        private void InitializaHoverAnimation()
        {
        }

        private void LoadComboBoxes()
        {
            for (int i = 2000; i <= 2100; i++)
            {
                cbStatus.Items.Add(i.ToString());
            }

            for (int i = 1; i <= 12; i++)
            {
                guna2ComboBox1.Items.Add(i.ToString());
            }

            cbStatus.SelectedItem = DateTime.Now.Year.ToString();
            guna2ComboBox1.SelectedItem = DateTime.Now.Month.ToString();
        }

        public void LoadCompanyRevenue(int year, int month)
        {
            try
            {
                dgvDashboard.Rows.Clear();
                var db = DatabaseRelated.Connection.DatabaseConnection.Instance;

                using (MySqlConnection conn = db.GetConnection())
                {
                    conn.Open();

                    using (MySqlCommand cmd = new MySqlCommand("GetAllCompanyRevenueByMonthYear", conn))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("p_year", year);
                        cmd.Parameters.AddWithValue("p_month", month);

                        using (var reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                decimal totalRevenue = reader["total_revenue"] != DBNull.Value
                                    ? Convert.ToDecimal(reader["total_revenue"])
                                    : 0;

                                decimal commission = reader["commission"] != DBNull.Value
                                    ? Convert.ToDecimal(reader["commission"])
                                    : 0;

                                dgvDashboard.Rows.Add(
                                    reader["company_name"]?.ToString(),
                                    reader["year"]?.ToString(),
                                    reader["month"]?.ToString(),
                                    $"₱{totalRevenue:N2}",
                                    $"₱{commission:N2}"
                                );
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading revenue: " + ex.Message);
            }
        }

        private void tbSearch_TextChanged(object sender, EventArgs e)
        {
        }

        private void cbStatus_SelectedIndexChanged(object sender, EventArgs e)
        {
            ReloadDashboardData();
        }

        private void guna2ComboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            ReloadDashboardData();
        }

        private void ReloadDashboardData()
        {
            if (cbStatus.SelectedItem == null || guna2ComboBox1.SelectedItem == null)
                return;

            int year = int.Parse(cbStatus.SelectedItem.ToString());
            int month = int.Parse(guna2ComboBox1.SelectedItem.ToString());

            LoadCompanyRevenue(year, month);
        }

        private void pnlCancelledTrips_Paint(object sender, EventArgs e)
        {
        }

        private void refreshTimer_Tick(object sender, EventArgs e)
        {
            if (cbStatus.SelectedItem == null || guna2ComboBox1.SelectedItem == null)
                return;

            LoadDynamicCompanyCards();

            int year = int.Parse(cbStatus.SelectedItem.ToString());
            int month = int.Parse(guna2ComboBox1.SelectedItem.ToString());

            LoadCompanyRevenue(year, month);
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            if (autoScrollTimer != null)
            {
                autoScrollTimer.Stop();
                autoScrollTimer.Dispose();
            }
            base.OnFormClosing(e);
        }
    }
}