using System;
using System.Linq;
using System.Windows.Forms;
using TransportManagement.Data;
using TransportManagement.Models;

namespace TransportManagement
{
    public partial class DriverManagementForm : Form
    {
        private int selectedDriverId = 0;

        public DriverManagementForm()
        {
            InitializeComponent();
            LoadDrivers();
            AttachEvents();
        }

        private void AttachEvents()
        {
            btnAdd.Click    += BtnAdd_Click;
            btnUpdate.Click += BtnUpdate_Click;
            btnDelete.Click += BtnDelete_Click;
            btnClear.Click  += (s, e) => ClearForm();
            dgvDrivers.CellClick += DgvDrivers_CellClick;
        }

        // ── Load (uses sp_SearchDrivers via DataService) ─────────────────────
        private void LoadDrivers(string? keyword = null)
        {
            try
            {
                var drivers = DataService.Instance.GetDrivers(keyword);

                dgvDrivers.DataSource = null;
                dgvDrivers.DataSource = drivers.Select(d => new
                {
                    d.Id,
                    d.FullName,
                    d.Phone,
                    d.LicenseNumber,
                    الحالة = d.Status switch
                    {
                        DriverStatus.Active   => "نشط",
                        DriverStatus.OnLeave  => "إجازة",
                        DriverStatus.Inactive => "غير نشط",
                        _ => d.Status.ToString()
                    },
                    التقييم = $"{d.Rating:F1} ★",
                    تصنيف_التقييم = DataService.Instance.GetDriverRatingLabel(d.Rating),
                    d.TotalTrips,
                    الحافلة  = d.AssignedBusPlate,
                    المكتب   = d.OfficeName
                }).ToList();

                if (dgvDrivers.Columns.Count > 0)
                {
                    dgvDrivers.Columns["Id"].HeaderText            = "الرقم";
                    dgvDrivers.Columns["FullName"].HeaderText      = "الاسم الكامل";
                    dgvDrivers.Columns["Phone"].HeaderText         = "رقم الجوال";
                    dgvDrivers.Columns["LicenseNumber"].HeaderText = "رقم الرخصة";
                    dgvDrivers.Columns["TotalTrips"].HeaderText    = "إجمالي الرحلات";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("خطأ في تحميل البيانات:\n" + ex.Message, "خطأ",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ── Cell Click ──────────────────────────────────────────────────────
        private void DgvDrivers_CellClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            var row = dgvDrivers.Rows[e.RowIndex];
            selectedDriverId = Convert.ToInt32(row.Cells["Id"].Value);

            txtFullName.Text = row.Cells["FullName"].Value?.ToString();
            txtPhone.Text    = row.Cells["Phone"].Value?.ToString();
            txtLicense.Text  = row.Cells["LicenseNumber"].Value?.ToString();

            // Show total revenue from DB Function fn_GetDriverRevenue
            if (DataService.Instance.IsConnected)
            {
                double revenue = DataService.Instance.GetDriverRevenue(selectedDriverId);
                lblDriverRevenue.Text = $"إجمالي الإيرادات: {revenue:N0} ر.س";
            }
        }

        // ── Add (uses sp_AddDriver) ─────────────────────────────────────────
        private void BtnAdd_Click(object? sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtFullName.Text) ||
                string.IsNullOrWhiteSpace(txtLicense.Text))
            {
                MessageBox.Show("يرجى إدخال الاسم ورقم الرخصة على الأقل", "تنبيه",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                var driver = new Driver
                {
                    FullName      = txtFullName.Text.Trim(),
                    Phone         = txtPhone.Text.Trim(),
                    LicenseNumber = txtLicense.Text.Trim(),
                    NationalId    = txtNationalId?.Text.Trim() ?? "0000000000",
                    BirthDate     = dtpBirthDate != null ? dtpBirthDate.Value : DateTime.Now.AddYears(-30),
                    Status        = Enum.TryParse(cmbStatus.SelectedItem?.ToString(), out DriverStatus st)
                                    ? st : DriverStatus.Active,
                    OfficeId      = 1,
                    Rating        = 5.0,
                    HireDate      = DateTime.Now
                };

                int newId = DataService.Instance.AddDriver(driver);

                if (newId > 0)
                    MessageBox.Show($"تم إضافة السائق بنجاح (رقم: {newId})", "نجاح",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                else
                    MessageBox.Show("تمت الإضافة (لا يوجد اتصال بالقاعدة)", "تنبيه",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);

                LoadDrivers();
                ClearForm();
            }
            catch (Exception ex)
            {
                MessageBox.Show("خطأ أثناء الإضافة:\n" + ex.Message, "خطأ",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ── Update ──────────────────────────────────────────────────────────
        private void BtnUpdate_Click(object? sender, EventArgs e)
        {
            if (selectedDriverId == 0)
            {
                MessageBox.Show("يرجى تحديد سائق أولاً", "تنبيه",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                var driver = new Driver
                {
                    Id            = selectedDriverId,
                    FullName      = txtFullName.Text.Trim(),
                    Phone         = txtPhone.Text.Trim(),
                    LicenseNumber = txtLicense.Text.Trim(),
                    Status        = Enum.TryParse(cmbStatus.SelectedItem?.ToString(), out DriverStatus st)
                                    ? st : DriverStatus.Active
                };

                DataService.Instance.UpdateDriver(driver);
                LoadDrivers();
                MessageBox.Show("تم تحديث بيانات السائق بنجاح", "نجاح",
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
            if (selectedDriverId == 0)
            {
                MessageBox.Show("يرجى تحديد سائق أولاً", "تنبيه",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var result = MessageBox.Show("هل أنت متأكد من حذف هذا السائق؟", "تأكيد الحذف",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (result != DialogResult.Yes) return;

            try
            {
                DataService.Instance.DeleteDriver(selectedDriverId);
                LoadDrivers();
                ClearForm();
                MessageBox.Show("تم حذف السائق بنجاح", "نجاح",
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
            selectedDriverId      = 0;
            lblDriverRevenue.Text = "";
            txtFullName.Clear();
            txtPhone.Clear();
            txtLicense.Clear();
            cmbStatus.SelectedIndex = 0;
        }
    }
}
