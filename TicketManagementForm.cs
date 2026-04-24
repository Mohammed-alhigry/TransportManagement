using System;
using System.Linq;
using System.Windows.Forms;
using TransportManagement.Data;
using TransportManagement.Models;

namespace TransportManagement
{
    public partial class TicketManagementForm : Form
    {
        private int selectedTicketId = 0;
        private List<Route> _routes = new();

        public TicketManagementForm()
        {
            InitializeComponent();
            LoadDropdowns();
            LoadTickets();
            AttachEvents();
        }

        private void AttachEvents()
        {
            btnAdd.Click    += BtnAdd_Click;
            btnDelete.Click += BtnDelete_Click;
            btnClear.Click  += (s, e) => ClearForm();
            dgvTickets.CellClick += DgvTickets_CellClick;
            cmbRoute.SelectedIndexChanged += (s, e) => UpdatePriceFromRoute();
        }

        // ── Dropdowns ───────────────────────────────────────────────────────
        private void LoadDropdowns()
        {
            _routes = DataService.Instance.GetRoutes().Where(r => r.IsActive).ToList();
            cmbRoute.DataSource    = _routes;
            cmbRoute.DisplayMember = "Name";
            cmbRoute.ValueMember   = "Id";
            cmbType.DataSource     = Enum.GetValues(typeof(TicketType));
        }

        private void UpdatePriceFromRoute()
        {
            if (cmbRoute.SelectedItem is Route r)
                txtPrice.Text = r.BasePrice.ToString("F2");
        }

        // ── Load (uses vw_TicketDetails via DataService) ─────────────────────
        private void LoadTickets()
        {
            try
            {
                var tickets = DataService.Instance.GetTickets();

                dgvTickets.DataSource = null;
                dgvTickets.DataSource = tickets.Select(t => new
                {
                    t.Id,
                    t.TicketNumber,
                    اسم_الراكب = t.PassengerName,
                    المسار      = t.RouteName,
                    النوع       = t.Type switch
                    {
                        TicketType.Single  => "فردية",
                        TicketType.Monthly => "شهرية",
                        TicketType.Weekly  => "أسبوعية",
                        TicketType.Student => "طلابية",
                        TicketType.Senior  => "كبار السن",
                        _ => t.Type.ToString()
                    },
                    السعر        = $"{t.Price:N0} ر.س",
                    تاريخ_الإصدار = t.IssuedAt.ToString("yyyy-MM-dd HH:mm"),
                    صالح_حتى    = t.ValidUntil?.ToString("yyyy-MM-dd") ?? "-",
                    مستخدمة     = t.IsUsed ? "✔" : "✘"
                }).ToList();

                if (dgvTickets.Columns.Count > 0)
                {
                    dgvTickets.Columns["Id"].HeaderText            = "الرقم";
                    dgvTickets.Columns["TicketNumber"].HeaderText  = "رقم التذكرة";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("خطأ في تحميل التذاكر:\n" + ex.Message, "خطأ",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ── Cell Click ──────────────────────────────────────────────────────
        private void DgvTickets_CellClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            selectedTicketId = Convert.ToInt32(dgvTickets.Rows[e.RowIndex].Cells["Id"].Value);
        }

        // ── Add (uses sp_IssueTicket) ────────────────────────────────────────
        private void BtnAdd_Click(object? sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtPassengerName.Text) || cmbRoute.SelectedValue == null)
            {
                MessageBox.Show("يرجى إدخال اسم الراكب واختيار المسار", "تنبيه",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                int    routeId  = (int)cmbRoute.SelectedValue;
                int    type     = (int)(TicketType)cmbType.SelectedItem!;
                double price    = double.TryParse(txtPrice.Text, out double p) ? p : 0;
                string passenger = txtPassengerName.Text.Trim();

                var (newId, ticketNum) = DataService.Instance.IssueTicket(passenger, routeId, type, price);

                if (newId > 0)
                    MessageBox.Show($"✔ تم إصدار التذكرة بنجاح\nرقم التذكرة: {ticketNum}", "نجاح",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                else
                    MessageBox.Show("تمت الإضافة (لا يوجد اتصال بالقاعدة)", "تنبيه",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);

                LoadTickets();
                ClearForm();
            }
            catch (Exception ex)
            {
                MessageBox.Show("خطأ أثناء إصدار التذكرة:\n" + ex.Message, "خطأ",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ── Delete ──────────────────────────────────────────────────────────
        private void BtnDelete_Click(object? sender, EventArgs e)
        {
            if (selectedTicketId == 0)
            {
                MessageBox.Show("يرجى تحديد تذكرة أولاً", "تنبيه",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var result = MessageBox.Show("هل أنت متأكد من حذف هذه التذكرة؟", "تأكيد الحذف",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (result != DialogResult.Yes) return;

            try
            {
                using var conn = new Microsoft.Data.SqlClient.SqlConnection(DatabaseHelper.ConnectionString);
                conn.Open();
                var cmd = new Microsoft.Data.SqlClient.SqlCommand(
                    "DELETE FROM Tickets WHERE Id=@id", conn);
                cmd.Parameters.AddWithValue("@id", selectedTicketId);
                cmd.ExecuteNonQuery();

                LoadTickets();
                ClearForm();
                MessageBox.Show("تم حذف التذكرة بنجاح", "نجاح",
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
            selectedTicketId = 0;
            txtPassengerName.Clear();
            txtPrice.Clear();
            if (cmbRoute.Items.Count > 0) cmbRoute.SelectedIndex = 0;
            if (cmbType.Items.Count  > 0) cmbType.SelectedIndex  = 0;
            UpdatePriceFromRoute();
        }
    }
}
