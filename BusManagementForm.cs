using System;
using System.Linq;
using System.Windows.Forms;
using TransportManagement.Data;
using TransportManagement.Models;

namespace TransportManagement
{
    public partial class BusManagementForm : Form
    {
        private int selectedBusId = 0;

        public BusManagementForm()
        {
            InitializeComponent();
            LoadBuses();
            AttachEvents();
        }

        private void AttachEvents()
        {
            btnAdd.Click    += BtnAdd_Click;
            btnUpdate.Click += BtnUpdate_Click;
            btnDelete.Click += BtnDelete_Click;
            btnClear.Click  += (s, e) => ClearForm();
            dgvBuses.CellClick += DgvBuses_CellClick;
        }

        // ── Load ────────────────────────────────────────────────────────────
        private void LoadBuses(string? keyword = null)
        {
            try
            {
                var buses = DataService.Instance.GetBuses(keyword);

                dgvBuses.DataSource = null;
                dgvBuses.DataSource = buses.Select(b => new
                {
                    b.Id,
                    b.PlateNumber,
                    b.Brand,
                    b.Model,
                    b.Capacity,
                    الحالة = b.Status switch
                    {
                        BusStatus.Active       => "نشط",
                        BusStatus.Maintenance  => "صيانة",
                        BusStatus.OutOfService => "خارج الخدمة",
                        _ => b.Status.ToString()
                    },
                    b.TotalTrips,
                    الإيرادات = $"{b.TotalRevenue:N0} ر.س",
                    المكتب = b.OfficeName,
                    السائق = b.AssignedDriverName
                }).ToList();

                if (dgvBuses.Columns.Count > 0)
                {
                    dgvBuses.Columns["Id"].HeaderText           = "الرقم";
                    dgvBuses.Columns["PlateNumber"].HeaderText  = "رقم اللوحة";
                    dgvBuses.Columns["Brand"].HeaderText        = "المصنع";
                    dgvBuses.Columns["Model"].HeaderText        = "الموديل";
                    dgvBuses.Columns["Capacity"].HeaderText     = "السعة";
                    dgvBuses.Columns["TotalTrips"].HeaderText   = "إجمالي الرحلات";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("خطأ في تحميل البيانات:\n" + ex.Message, "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ── Cell Click ──────────────────────────────────────────────────────
        private void DgvBuses_CellClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            var row = dgvBuses.Rows[e.RowIndex];
            selectedBusId = Convert.ToInt32(row.Cells["Id"].Value);

            txtPlateNumber.Text = row.Cells["PlateNumber"].Value?.ToString();
            txtBrand.Text       = row.Cells["Brand"].Value?.ToString();
            txtModel.Text       = row.Cells["Model"].Value?.ToString();
            txtCapacity.Text    = row.Cells["Capacity"].Value?.ToString();

            // Show utilization using DB Function
            if (DataService.Instance.IsConnected)
            {
                double util = DataService.Instance.GetBusUtilization(selectedBusId);
                bool available = DataService.Instance.IsBusAvailable(selectedBusId);
                lblUtilization.Text = $"الاستخدام: {util:F1}%  |  {(available ? "✔ متاحة" : "✘ في رحلة")}";
            }
        }

        // ── Add (uses sp_AddBus) ────────────────────────────────────────────
        private void BtnAdd_Click(object? sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtPlateNumber.Text))
            {
                MessageBox.Show("يرجى إدخال رقم اللوحة", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                var bus = new Bus
                {
                    PlateNumber = txtPlateNumber.Text.Trim(),
                    Brand       = txtBrand.Text.Trim(),
                    Model       = txtModel.Text.Trim(),
                    Capacity    = int.TryParse(txtCapacity.Text, out int cap) ? cap : 50,
                    Status      = Enum.TryParse(cmbStatus.SelectedItem?.ToString(), out BusStatus st) ? st : BusStatus.Active,
                    Year        = DateTime.Now.Year,
                    OfficeId    = 1  // default office; update if you have office ComboBox
                };

                int newId = DataService.Instance.AddBus(bus);

                if (newId > 0)
                    MessageBox.Show($"تم إضافة الحافلة بنجاح (رقم: {newId})", "نجاح", MessageBoxButtons.OK, MessageBoxIcon.Information);
                else
                    MessageBox.Show("تمت الإضافة في الذاكرة (لا يوجد اتصال بالقاعدة)", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);

                LoadBuses();
                ClearForm();
            }
            catch (Exception ex)
            {
                MessageBox.Show("خطأ أثناء الإضافة:\n" + ex.Message, "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ── Update ──────────────────────────────────────────────────────────
        private void BtnUpdate_Click(object? sender, EventArgs e)
        {
            if (selectedBusId == 0)
            {
                MessageBox.Show("يرجى تحديد حافلة أولاً", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                var bus = new Bus
                {
                    Id          = selectedBusId,
                    PlateNumber = txtPlateNumber.Text.Trim(),
                    Brand       = txtBrand.Text.Trim(),
                    Model       = txtModel.Text.Trim(),
                    Capacity    = int.TryParse(txtCapacity.Text, out int cap) ? cap : 50,
                    Status      = Enum.TryParse(cmbStatus.SelectedItem?.ToString(), out BusStatus st) ? st : BusStatus.Active
                };

                DataService.Instance.UpdateBus(bus);
                LoadBuses();
                MessageBox.Show("تم تحديث بيانات الحافلة بنجاح", "نجاح", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("خطأ أثناء التحديث:\n" + ex.Message, "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ── Delete ──────────────────────────────────────────────────────────
        private void BtnDelete_Click(object? sender, EventArgs e)
        {
            if (selectedBusId == 0)
            {
                MessageBox.Show("يرجى تحديد حافلة أولاً", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var result = MessageBox.Show("هل أنت متأكد من حذف هذه الحافلة؟", "تأكيد الحذف",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result != DialogResult.Yes) return;

            try
            {
                DataService.Instance.DeleteBus(selectedBusId);
                LoadBuses();
                ClearForm();
                MessageBox.Show("تم حذف الحافلة بنجاح", "نجاح", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("خطأ أثناء الحذف:\n" + ex.Message, "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ── Helpers ─────────────────────────────────────────────────────────
        private void ClearForm()
        {
            selectedBusId          = 0;
            lblUtilization.Text    = "";
            txtPlateNumber.Clear();
            txtBrand.Clear();
            txtModel.Clear();
            txtCapacity.Clear();
            cmbStatus.SelectedIndex = 0;
        }
    }
}
