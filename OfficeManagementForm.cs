using System;
using System.Linq;
using System.Windows.Forms;
using TransportManagement.Data;
using TransportManagement.Models;

namespace TransportManagement
{
    public partial class OfficeManagementForm : Form
    {
        private int selectedOfficeId = 0;

        public OfficeManagementForm()
        {
            InitializeComponent();
            LoadOffices();
            AttachEvents();
        }

        private void AttachEvents()
        {
            btnAdd.Click += BtnAdd_Click;
            btnUpdate.Click += BtnUpdate_Click;
            btnDelete.Click += BtnDelete_Click;
            btnClear.Click += (s, e) => ClearForm();
            dgvOffices.CellClick += DgvOffices_CellClick;
        }

        private void LoadOffices()
        {
            dgvOffices.DataSource = null;
            dgvOffices.DataSource = DataService.Instance.Offices.Select(o => new {
                o.Id,
                o.Name,
                o.Address,
                o.Manager,
                o.Phone,
                o.BusCount,
                o.DriverCount,
                o.IsActive
            }).ToList();

            if (dgvOffices.Columns.Count > 0)
            {
                dgvOffices.Columns["Id"].HeaderText = "الرقم";
                dgvOffices.Columns["Name"].HeaderText = "اسم المكتب/الفرع";
                dgvOffices.Columns["Address"].HeaderText = "العنوان";
                dgvOffices.Columns["Manager"].HeaderText = "المدير";
                dgvOffices.Columns["Phone"].HeaderText = "رقم الهاتف";
                dgvOffices.Columns["BusCount"].HeaderText = "عدد الحافلات";
                dgvOffices.Columns["DriverCount"].HeaderText = "عدد السائقين";
                dgvOffices.Columns["IsActive"].HeaderText = "نشط";
            }
        }

        private void DgvOffices_CellClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                var row = dgvOffices.Rows[e.RowIndex];
                selectedOfficeId = Convert.ToInt32(row.Cells["Id"].Value);
                
                var office = DataService.Instance.Offices.FirstOrDefault(o => o.Id == selectedOfficeId);
                if (office != null)
                {
                    txtName.Text = office.Name;
                    txtAddress.Text = office.Address;
                    txtPhone.Text = office.Phone;
                    txtEmail.Text = office.Email;
                    txtManager.Text = office.Manager;
                    chkIsActive.Checked = office.IsActive;
                }
            }
        }

        private void BtnAdd_Click(object? sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtName.Text))
            {
                MessageBox.Show("يرجى إدخال اسم المكتب/الفرع", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int newId = DataService.Instance.Offices.Any() ? DataService.Instance.Offices.Max(o => o.Id) + 1 : 1;
            
            var office = new Office
            {
                Id = newId,
                Name = txtName.Text,
                Address = txtAddress.Text,
                Phone = txtPhone.Text,
                Email = txtEmail.Text,
                Manager = txtManager.Text,
                IsActive = chkIsActive.Checked,
                CreatedAt = DateTime.Now
            };

            DataService.Instance.Offices.Add(office);
            LoadOffices();
            ClearForm();
            MessageBox.Show("تم إضافة المكتب بنجاح", "نجاح", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void BtnUpdate_Click(object? sender, EventArgs e)
        {
            if (selectedOfficeId == 0) return;

            var office = DataService.Instance.Offices.FirstOrDefault(o => o.Id == selectedOfficeId);
            if (office != null)
            {
                office.Name = txtName.Text;
                office.Address = txtAddress.Text;
                office.Phone = txtPhone.Text;
                office.Email = txtEmail.Text;
                office.Manager = txtManager.Text;
                office.IsActive = chkIsActive.Checked;

                LoadOffices();
                MessageBox.Show("تم تحديث بيانات المكتب بنجاح", "نجاح", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void BtnDelete_Click(object? sender, EventArgs e)
        {
            if (selectedOfficeId == 0) return;

            var result = MessageBox.Show("هل أنت متأكد من حذف هذا المكتب؟", "تأكيد الحذف", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (result == DialogResult.Yes)
            {
                var office = DataService.Instance.Offices.FirstOrDefault(o => o.Id == selectedOfficeId);
                if (office != null)
                {
                    DataService.Instance.Offices.Remove(office);
                    LoadOffices();
                    ClearForm();
                }
            }
        }

        private void ClearForm()
        {
            selectedOfficeId = 0;
            txtName.Clear();
            txtAddress.Clear();
            txtPhone.Clear();
            txtEmail.Clear();
            txtManager.Clear();
            chkIsActive.Checked = true;
        }
    }
}
