using System;
using System.Linq;
using System.Windows.Forms;
using TransportManagement.Data;
using TransportManagement.Models;

namespace TransportManagement
{
    public partial class TripManagementForm : Form
    {
        private int selectedTripId = 0;

        public TripManagementForm()
        {
            InitializeComponent();
            LoadDropdowns();
            LoadTrips();
            AttachEvents();
        }

        private void AttachEvents()
        {
            btnAdd.Click      += BtnAdd_Click;
            btnUpdate.Click   += BtnUpdate_Click;
            btnDelete.Click   += BtnDelete_Click;
            btnClear.Click    += (s, e) => ClearForm();
            btnComplete.Click += BtnComplete_Click;   // uses sp_CompleteTrip
            dgvTrips.CellClick += DgvTrips_CellClick;
        }

        // ── Dropdowns ───────────────────────────────────────────────────────
        private void LoadDropdowns()
        {
            var routes  = DataService.Instance.GetRoutes().Where(r => r.IsActive).ToList();
            var buses   = DataService.Instance.GetBuses(status: 0);   // Active buses
            var drivers = DataService.Instance.GetDrivers(status: 0); // Active drivers

            cmbRoute.DataSource    = routes;
            cmbRoute.DisplayMember = "Name";
            cmbRoute.ValueMember   = "Id";

            cmbBus.DataSource    = buses;
            cmbBus.DisplayMember = "PlateNumber";
            cmbBus.ValueMember   = "Id";

            cmbDriver.DataSource    = drivers;
            cmbDriver.DisplayMember = "FullName";
            cmbDriver.ValueMember   = "Id";

            cmbStatus.DataSource = Enum.GetValues(typeof(TripStatus));
        }

        // ── Load (uses vw_TripDetails via DataService) ──────────────────────
        private void LoadTrips()
        {
            try
            {
                var trips = DataService.Instance.GetTrips();

                dgvTrips.DataSource = null;
                dgvTrips.DataSource = trips.Select(t => new
                {
                    t.Id,
                    المسار        = t.RouteName,
                    الحافلة       = t.BusPlate,
                    السائق        = t.DriverName,
                    وقت_الانطلاق  = t.DepartureTime.ToString("yyyy-MM-dd HH:mm"),
                    وقت_الوصول    = t.ArrivalTime?.ToString("yyyy-MM-dd HH:mm") ?? "-",
                    الحالة        = t.Status switch
                    {
                        TripStatus.Scheduled  => "مجدولة",
                        TripStatus.InProgress => "جارية",
                        TripStatus.Completed  => "مكتملة",
                        TripStatus.Cancelled  => "ملغاة",
                        _ => t.Status.ToString()
                    },
                    الركاب        = t.PassengerCount,
                    الإيراد       = $"{t.Revenue:N0} ر.س"
                }).ToList();

                if (dgvTrips.Columns.Count > 0)
                    dgvTrips.Columns["Id"].HeaderText = "الرقم";
            }
            catch (Exception ex)
            {
                MessageBox.Show("خطأ في تحميل الرحلات:\n" + ex.Message, "خطأ",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ── Cell Click ──────────────────────────────────────────────────────
        private void DgvTrips_CellClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            selectedTripId = Convert.ToInt32(dgvTrips.Rows[e.RowIndex].Cells["Id"].Value);
            dtpDeparture.Value = DateTime.Now;
        }

        // ── Add (uses sp_AddTrip) ───────────────────────────────────────────
        private void BtnAdd_Click(object? sender, EventArgs e)
        {
            if (cmbRoute.SelectedValue == null || cmbBus.SelectedValue == null || cmbDriver.SelectedValue == null)
            {
                MessageBox.Show("يرجى اختيار المسار، الحافلة، والسائق", "تنبيه",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                int routeId  = (int)cmbRoute.SelectedValue;
                int busId    = (int)cmbBus.SelectedValue;
                int driverId = (int)cmbDriver.SelectedValue;

                // Check bus availability using fn_IsBusAvailable
                if (!DataService.Instance.IsBusAvailable(busId))
                {
                    MessageBox.Show("الحافلة المختارة في رحلة حالياً، يرجى اختيار حافلة أخرى", "تنبيه",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                int newId = DataService.Instance.AddTrip(routeId, busId, driverId, dtpDeparture.Value);

                if (newId > 0)
                    MessageBox.Show($"تم إضافة الرحلة بنجاح (رقم: {newId})", "نجاح",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                else
                    MessageBox.Show("تمت الإضافة (لا يوجد اتصال بالقاعدة)", "تنبيه",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);

                LoadTrips();
                ClearForm();
            }
            catch (Exception ex)
            {
                MessageBox.Show("خطأ أثناء إضافة الرحلة:\n" + ex.Message, "خطأ",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ── Complete Trip (uses sp_CompleteTrip → triggers trg_UpdateBusAndDriverTrips) ──
        private void BtnComplete_Click(object? sender, EventArgs e)
        {
            if (selectedTripId == 0)
            {
                MessageBox.Show("يرجى تحديد رحلة أولاً", "تنبيه",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                int    passengers = int.TryParse(txtPassengers.Text, out int p) ? p : 0;
                double revenue    = double.TryParse(txtRevenue.Text, out double r) ? r : 0;

                DataService.Instance.CompleteTrip(
                    selectedTripId,
                    dtpArrival.Checked ? dtpArrival.Value : DateTime.Now,
                    passengers,
                    revenue);

                // Trigger trg_UpdateBusAndDriverTrips fires automatically in DB
                // Trigger trg_NotifyTripCompleted also fires automatically
                MessageBox.Show("✔ تم إغلاق الرحلة بنجاح\nتم تحديث إحصائيات الحافلة والسائق تلقائياً.", "نجاح",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);

                LoadTrips();
                ClearForm();
            }
            catch (Exception ex)
            {
                MessageBox.Show("خطأ أثناء إغلاق الرحلة:\n" + ex.Message, "خطأ",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ── Update (status only) ────────────────────────────────────────────
        private void BtnUpdate_Click(object? sender, EventArgs e)
        {
            if (selectedTripId == 0)
            {
                MessageBox.Show("يرجى تحديد رحلة أولاً", "تنبيه",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                int status = (int)(TripStatus)cmbStatus.SelectedItem!;
                using var conn = new Microsoft.Data.SqlClient.SqlConnection(DatabaseHelper.ConnectionString);
                conn.Open();
                var cmd = new Microsoft.Data.SqlClient.SqlCommand(
                    "UPDATE Trips SET Status=@s WHERE Id=@id", conn);
                cmd.Parameters.AddWithValue("@s", status);
                cmd.Parameters.AddWithValue("@id", selectedTripId);
                cmd.ExecuteNonQuery();

                LoadTrips();
                MessageBox.Show("تم تحديث حالة الرحلة بنجاح", "نجاح",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("خطأ أثناء التحديث:\n" + ex.Message, "خطأ",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ── Delete ──────────────────────────────────────────────────────────
        private void BtnDelete_Click(object? sender, EventArgs e)
        {
            if (selectedTripId == 0) return;

            var result = MessageBox.Show("هل أنت متأكد من حذف هذه الرحلة؟", "تأكيد الحذف",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (result != DialogResult.Yes) return;

            try
            {
                using var conn = new Microsoft.Data.SqlClient.SqlConnection(DatabaseHelper.ConnectionString);
                conn.Open();
                var cmd = new Microsoft.Data.SqlClient.SqlCommand(
                    "DELETE FROM Trips WHERE Id=@id", conn);
                cmd.Parameters.AddWithValue("@id", selectedTripId);
                cmd.ExecuteNonQuery();

                LoadTrips();
                ClearForm();
                MessageBox.Show("تم حذف الرحلة بنجاح", "نجاح",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("خطأ أثناء الحذف:\n" + ex.Message, "خطأ",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ── Helpers ─────────────────────────────────────────────────────────
        private void ClearForm()
        {
            selectedTripId = 0;
            if (cmbRoute.Items.Count  > 0) cmbRoute.SelectedIndex  = 0;
            if (cmbBus.Items.Count    > 0) cmbBus.SelectedIndex    = 0;
            if (cmbDriver.Items.Count > 0) cmbDriver.SelectedIndex = 0;
            if (cmbStatus.Items.Count > 0) cmbStatus.SelectedIndex = 0;
            dtpDeparture.Value = DateTime.Now;
            dtpArrival.Checked = false;
            txtPassengers.Clear();
            txtRevenue.Clear();
            txtNotes?.Clear();
        }
    }
}
