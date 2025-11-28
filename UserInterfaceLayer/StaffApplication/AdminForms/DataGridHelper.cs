using System;
using System.Drawing;
using System.Windows.Forms;
using Domain.Entities;
using UserInterfaceLayer.StaffApplication.AdminForms; // for EditReservation, EditRoutes, EditTrips

namespace UserInterfaceLayer.StaffApplication.Helpers
{
    public static class DataGridHelper
    {
        public static void ApplyDefaultStyle(DataGridView dgv)
        {
            dgv.Cursor = Cursors.Default;

            dgv.CellMouseMove += (s, e) =>
            {
                if (e.RowIndex >= 0 && e.ColumnIndex >= 0)
                {
                    string colName = dgv.Columns[e.ColumnIndex].Name;
                    dgv.Cursor = (colName == "dgvEdit" || colName == "dgvDelete") ? Cursors.Hand : Cursors.Default;
                }
                else
                {
                    dgv.Cursor = Cursors.Default;
                }
            };
        }

        public static void SetReadOnlyExceptButtons(DataGridView dgv)
        {
            foreach (DataGridViewColumn col in dgv.Columns)
            {
                if (col.Name != "dgvEdit" && col.Name != "dgvDelete")
                    col.ReadOnly = true;
            }
        }

        public static void HandleCellClick(object sender, DataGridViewCellEventArgs e)
        {
            var dgv = sender as DataGridView;
            if (dgv == null || e.RowIndex < 0) return;

            var row = dgv.Rows[e.RowIndex];
            string id = row.Cells[0].Value?.ToString() ?? "";

            if (dgv.Columns[e.ColumnIndex].Name == "dgvEdit")
            {
                Form editForm = null;

                if (dgv.Name == "dgvReservations")
                    editForm = new EditReservation();
                else if (dgv.Name == "dgvRoutes")
                {
                    var ent = new Route
                    {
                        RouteId = Convert.ToInt64(row.Cells[0].Value),
                        Origin = row.Cells[1].Value?.ToString(),
                        Destination = row.Cells[2].Value?.ToString(),
                        TravelTime = Convert.ToInt32(row.Cells[3].Value),
                        IsActive = row.Cells[4].Value?.ToString() == "Active"

                    };
                    editForm = new EditRoutes(ent);
                }
                else if (dgv.Name == "dgvTrips")
                {
                    var ent = new TripDetails
                    {
                        TripId = Convert.ToInt64(row.Cells[0].Value),
                        Origin = row.Cells[1].Value?.ToString(),
                        Destination = row.Cells[2].Value?.ToString(),
                        BusType = row.Cells[3].Value?.ToString(),
                        TripDate = Convert.ToDateTime(row.Cells[4].Value),
                        DepartureTime = TimeSpan.Parse(row.Cells[5].Value?.ToString() ?? "00:00:00"),
                        ArrivalTime = TimeSpan.Parse(row.Cells[6].Value?.ToString() ?? "00:00:00"),
                        Status = row.Cells[7].Value?.ToString(),
                        Fare = Convert.ToDecimal(row.Cells[8].Value),
                        PlateNo = row.Cells[9].Value?.ToString()
                    };

                    editForm = new EditTrips(ent);
                }
                    

                if (editForm != null)
                {
                    editForm.StartPosition = FormStartPosition.CenterScreen;
                    editForm.TopMost = true;
                    editForm.ShowDialog();
                }
            }

            else if (dgv.Columns[e.ColumnIndex].Name == "dgvDelete")
            {
                var confirm = MessageBox.Show(
                    $"Are you sure you want to delete record {id}?",
                    "Confirm Delete",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning);

                if (confirm == DialogResult.Yes)
                {
                    dgv.Rows.RemoveAt(e.RowIndex);
                }
            }
        }
    }
}
