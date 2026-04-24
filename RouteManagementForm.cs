using System;
using System.Linq;
using System.Windows.Forms;
using TransportManagement.Data;
using TransportManagement.Models;

namespace TransportManagement
{
    public partial class RouteManagementForm : Form
    {
        private int selectedRouteId = 0;

        public RouteManagementForm()
        {
            InitializeComponent();
            LoadRoutes();
            AttachEvents();
        }

        private void AttachEvents()
        {
            btnAdd.Click += BtnAdd_Click;
            btnUpdate.Click += BtnUpdate_Click;
            btnDelete.Click += BtnDelete_Click;
            btnClear.Click += (s, e) => ClearForm();
            dgvRoutes.CellClick += DgvRoutes_CellClick;
        }

        // ── Load ────────────────────────────────────────────────────────────
        private void LoadRoutes()
        {
            try
            {
                var routes = DataService.Instance.GetRoutes();

                dgvRoutes.DataSource = null;
                dgvRoutes.DataSource = routes.Select(r => new {
                    r.Id,
                    r.Code,
                    r.Name,
                    r.StartStation,
                    r.EndStation,
                    r.Distance,
                    r.BasePrice,
                    r.IsActive,
                    r.TotalTrips,
                    TotalRevenue = $"{r.TotalRevenue:N0} ر.س"
                }).ToList();

                if (dgvRoutes.Columns.Count > 0)
                {
                    dgvRoutes.Columns["Id"].HeaderText = "الرقم";
                    dgvRoutes.Columns["Code"].HeaderText = "رمز المسار";
                    dgvRoutes.Columns["Name"].HeaderText = "اسم المسار";
                    dgvRoutes.Columns["StartStation"].HeaderText = "محطة الانطلاق";
                    dgvRoutes.Columns["EndStation"].HeaderText = "محطة الوصول";
                    dgvRoutes.Columns["Distance"].HeaderText = "المسافة (كم)";
                    dgvRoutes.Columns["BasePrice"].HeaderText = "السعر الأساسي";
                    dgvRoutes.Columns["IsActive"].HeaderText = "نشط";
                    dgvRoutes.Columns["TotalTrips"].HeaderText = "إجمالي الرحلات";
                    dgvRoutes.Columns["TotalRevenue"].HeaderText = "الإيرادات";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("خطأ في تحميل البيانات:\n" + ex.Message, "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ── Cell Click ──────────────────────────────────────────────────────
        private void DgvRoutes_CellClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                var row = dgvRoutes.Rows[e.RowIndex];
                selectedRouteId = Convert.ToInt32(row.Cells["Id"].Value);
                
                txtCode.Text = row.Cells["Code"].Value?.ToString();
                txtName.Text = row.Cells["Name"].Value?.ToString();
                txtStartStation.Text = row.Cells["StartStation"].Value?.ToString();
                txtEndStation.Text = row.Cells["EndStation"].Value?.ToString();
                txtDistance.Text = row.Cells["Distance"].Value?.ToString();
                txtBasePrice.Text = row.Cells["BasePrice"].Value?.ToString();
                chkIsActive.Checked = Convert.ToBoolean(row.Cells["IsActive"].Value);

                if (DataService.Instance.IsConnected)
                {
                    // Use DB functions
                    double revenue = DataService.Instance.GetRouteRevenue(selectedRouteId);
                    int ticketCount = DataService.Instance.GetRouteTicketCount(selectedRouteId);
                    
                    groupBox1.Text = $"بيانات المسار - الإيرادات: {revenue:N0} | التذاكر: {ticketCount}";
                }
            }
        }

        private void BtnAdd_Click(object? sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtName.Text) || string.IsNullOrWhiteSpace(txtCode.Text))
            {
                MessageBox.Show("يرجى إدخال اسم المسار ورمزه", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                var route = new Route
                {
                    Code = txtCode.Text.Trim(),
                    Name = txtName.Text.Trim(),
                    StartStation = txtStartStation.Text.Trim(),
                    EndStation = txtEndStation.Text.Trim(),
                    Distance = double.TryParse(txtDistance.Text, out double dist) ? dist : 0,
                    BasePrice = double.TryParse(txtBasePrice.Text, out double price) ? price : 0,
                    IsActive = chkIsActive.Checked
                };

                if (DataService.Instance.IsConnected)
                {
                    // Add to DB directly using SqlCommand in a real scenario
                    using var conn = new Microsoft.Data.SqlClient.SqlConnection(DatabaseHelper.ConnectionString);
                    conn.Open();
                    var cmd = new Microsoft.Data.SqlClient.SqlCommand(
                        "INSERT INTO Routes (Code, Name, StartStation, EndStation, Distance, BasePrice, IsActive) VALUES (@c, @n, @ss, @es, @d, @bp, @ia)", conn);
                    cmd.Parameters.AddWithValue("@c", route.Code);
                    cmd.Parameters.AddWithValue("@n", route.Name);
                    cmd.Parameters.AddWithValue("@ss", route.StartStation);
                    cmd.Parameters.AddWithValue("@es", route.EndStation);
                    cmd.Parameters.AddWithValue("@d", route.Distance);
                    cmd.Parameters.AddWithValue("@bp", route.BasePrice);
                    cmd.Parameters.AddWithValue("@ia", route.IsActive);
                    cmd.ExecuteNonQuery();
                }

                LoadRoutes();
                ClearForm();
                MessageBox.Show("تم إضافة المسار بنجاح", "نجاح", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("خطأ أثناء الإضافة:\n" + ex.Message, "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnUpdate_Click(object? sender, EventArgs e)
        {
            if (selectedRouteId == 0) return;

            try
            {
                if (DataService.Instance.IsConnected)
                {
                    using var conn = new Microsoft.Data.SqlClient.SqlConnection(DatabaseHelper.ConnectionString);
                    conn.Open();
                    var cmd = new Microsoft.Data.SqlClient.SqlCommand(
                        "UPDATE Routes SET Code=@c, Name=@n, StartStation=@ss, EndStation=@es, Distance=@d, BasePrice=@bp, IsActive=@ia WHERE Id=@id", conn);
                    cmd.Parameters.AddWithValue("@c", txtCode.Text.Trim());
                    cmd.Parameters.AddWithValue("@n", txtName.Text.Trim());
                    cmd.Parameters.AddWithValue("@ss", txtStartStation.Text.Trim());
                    cmd.Parameters.AddWithValue("@es", txtEndStation.Text.Trim());
                    cmd.Parameters.AddWithValue("@d", double.TryParse(txtDistance.Text, out double d) ? d : 0);
                    cmd.Parameters.AddWithValue("@bp", double.TryParse(txtBasePrice.Text, out double bp) ? bp : 0);
                    cmd.Parameters.AddWithValue("@ia", chkIsActive.Checked);
                    cmd.Parameters.AddWithValue("@id", selectedRouteId);
                    cmd.ExecuteNonQuery();
                }

                LoadRoutes();
                MessageBox.Show("تم تحديث بيانات المسار بنجاح", "نجاح", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("خطأ أثناء التحديث:\n" + ex.Message, "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnDelete_Click(object? sender, EventArgs e)
        {
            if (selectedRouteId == 0) return;

            var result = MessageBox.Show("هل أنت متأكد من حذف هذا المسار؟", "تأكيد الحذف", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (result == DialogResult.Yes)
            {
                try
                {
                    if (DataService.Instance.IsConnected)
                    {
                        using var conn = new Microsoft.Data.SqlClient.SqlConnection(DatabaseHelper.ConnectionString);
                        conn.Open();
                        var cmd = new Microsoft.Data.SqlClient.SqlCommand("DELETE FROM Routes WHERE Id=@id", conn);
                        cmd.Parameters.AddWithValue("@id", selectedRouteId);
                        cmd.ExecuteNonQuery();
                    }

                    LoadRoutes();
                    ClearForm();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("خطأ أثناء الحذف:\n" + ex.Message, "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void ClearForm()
        {
            selectedRouteId = 0;
            txtCode.Clear();
            txtName.Clear();
            txtStartStation.Clear();
            txtEndStation.Clear();
            txtDistance.Clear();
            txtBasePrice.Clear();
            chkIsActive.Checked = true;
            groupBox1.Text = "بيانات المسار";
        }
    }
}
