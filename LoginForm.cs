using System;
using System.Windows.Forms;
using TransportManagement.Data;

namespace TransportManagement
{
    public partial class LoginForm : Form
    {
        public LoginForm()
        {
            InitializeComponent();
            AttachEvents();
        }

        private void AttachEvents()
        {
            btnClose.Click += (s, e) => Application.Exit();
            btnLogin.Click += BtnLogin_Click;
            
            // Social Login Mocks
            btnGoogle.Click += (s, e) => MessageBox.Show("جاري تسجيل الدخول عبر حساب Google...", "Google Login", MessageBoxButtons.OK, MessageBoxIcon.Information);
            btnFacebook.Click += (s, e) => MessageBox.Show("جاري تسجيل الدخول عبر حساب Facebook...", "Facebook Login", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void BtnLogin_Click(object? sender, EventArgs e)
        {
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text;

            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
            {
                MessageBox.Show("الرجاء إدخال اسم المستخدم وكلمة المرور", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var user = DataService.Instance.Authenticate(username, password);
            if (user != null)
            {
                lblError.Visible = false;
                // Open Dashboard
                this.Hide();
                new DashboardForm().ShowDialog();
                this.Close();
            }
            else
            {
                lblError.Visible = true;
            }
        }
    }
}
