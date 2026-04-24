namespace TransportManagement
{
    partial class LoginForm
    {
        private System.ComponentModel.IContainer components = null;
        
        private Guna.UI2.WinForms.Guna2Panel panelLeft;
        private Guna.UI2.WinForms.Guna2Panel panelRight;
        private Guna.UI2.WinForms.Guna2TextBox txtUsername;
        private Guna.UI2.WinForms.Guna2TextBox txtPassword;
        private Guna.UI2.WinForms.Guna2Button btnLogin;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblSubtitle;
        private Guna.UI2.WinForms.Guna2Button btnClose;
        private Guna.UI2.WinForms.Guna2Button btnGoogle;
        private Guna.UI2.WinForms.Guna2Button btnFacebook;
        private Guna.UI2.WinForms.Guna2DragControl dragControl;
        private Guna.UI2.WinForms.Guna2Elipse elipse;
        private System.Windows.Forms.Label lblBrand;
        private System.Windows.Forms.Label lblError;
        private Guna.UI2.WinForms.Guna2PictureBox picLogo;
        
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            
            this.panelLeft = new Guna.UI2.WinForms.Guna2Panel();
            this.panelRight = new Guna.UI2.WinForms.Guna2Panel();
            this.txtUsername = new Guna.UI2.WinForms.Guna2TextBox();
            this.txtPassword = new Guna.UI2.WinForms.Guna2TextBox();
            this.btnLogin = new Guna.UI2.WinForms.Guna2Button();
            this.btnGoogle = new Guna.UI2.WinForms.Guna2Button();
            this.btnFacebook = new Guna.UI2.WinForms.Guna2Button();
            this.btnClose = new Guna.UI2.WinForms.Guna2Button();
            this.lblTitle = new System.Windows.Forms.Label();
            this.lblSubtitle = new System.Windows.Forms.Label();
            this.lblBrand = new System.Windows.Forms.Label();
            this.lblError = new System.Windows.Forms.Label();
            this.picLogo = new Guna.UI2.WinForms.Guna2PictureBox();
            this.dragControl = new Guna.UI2.WinForms.Guna2DragControl(this.components);
            this.elipse = new Guna.UI2.WinForms.Guna2Elipse(this.components);

            ((System.ComponentModel.ISupportInitialize)(this.picLogo)).BeginInit();
            this.SuspendLayout();

            // elipse
            this.elipse.TargetControl = this;
            this.elipse.BorderRadius = 20;

            // dragControl
            this.dragControl.TargetControl = this.panelLeft;
            this.dragControl.UseTransparentDrag = true;

            // panelLeft (Brand/Image side) - In RTL, Dock.Left goes to the right side of the screen visually.
            this.panelLeft.Dock = System.Windows.Forms.DockStyle.Left;
            this.panelLeft.Width = 400;
            this.panelLeft.FillColor = System.Drawing.Color.FromArgb(37, 99, 235); // Primary Blue
            this.panelLeft.Controls.Add(this.picLogo);
            this.panelLeft.Controls.Add(this.lblBrand);
            
            // picLogo
            this.picLogo.Location = new System.Drawing.Point(50, 100);
            this.picLogo.Size = new System.Drawing.Size(300, 200);
            this.picLogo.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picLogo.BackColor = System.Drawing.Color.Transparent;
            this.picLogo.UseTransparentBackground = true;
            try { this.picLogo.Image = System.Drawing.Image.FromFile(System.IO.Path.Combine(System.Windows.Forms.Application.StartupPath, @"Resources\logo.png")); } catch { }

            // lblBrand
            this.lblBrand.AutoSize = true;
            this.lblBrand.Font = new System.Drawing.Font("Segoe UI", 28F, System.Drawing.FontStyle.Bold);
            this.lblBrand.ForeColor = System.Drawing.Color.White;
            this.lblBrand.Location = new System.Drawing.Point(50, 320);
            this.lblBrand.Text = "نظام إدارة\nالنقل العام";
            this.lblBrand.BackColor = System.Drawing.Color.Transparent;
            this.lblBrand.RightToLeft = System.Windows.Forms.RightToLeft.Yes;

            // panelRight (Login side)
            this.panelRight.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelRight.BackColor = System.Drawing.Color.White;
            this.panelRight.Controls.Add(this.btnClose);
            this.panelRight.Controls.Add(this.lblTitle);
            this.panelRight.Controls.Add(this.lblSubtitle);
            this.panelRight.Controls.Add(this.txtUsername);
            this.panelRight.Controls.Add(this.txtPassword);
            this.panelRight.Controls.Add(this.lblError);
            this.panelRight.Controls.Add(this.btnLogin);
            this.panelRight.Controls.Add(this.btnGoogle);
            this.panelRight.Controls.Add(this.btnFacebook);

            // btnClose
            this.btnClose.Anchor = (System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left);
            this.btnClose.FillColor = System.Drawing.Color.Transparent;
            this.btnClose.ForeColor = System.Drawing.Color.Gray;
            this.btnClose.Size = new System.Drawing.Size(40, 40);
            this.btnClose.Location = new System.Drawing.Point(10, 10);
            this.btnClose.Text = "X";
            this.btnClose.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.btnClose.Cursor = System.Windows.Forms.Cursors.Hand;
            
            // lblTitle
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 22F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.lblTitle.Location = new System.Drawing.Point(50, 70);
            this.lblTitle.Text = "مرحباً بعودتك";
            this.lblTitle.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            
            // lblSubtitle
            this.lblSubtitle.AutoSize = true;
            this.lblSubtitle.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblSubtitle.ForeColor = System.Drawing.Color.Gray;
            this.lblSubtitle.Location = new System.Drawing.Point(55, 120);
            this.lblSubtitle.Text = "يرجى تسجيل الدخول للوصول إلى لوحة التحكم";
            this.lblSubtitle.RightToLeft = System.Windows.Forms.RightToLeft.Yes;

            // txtUsername
            this.txtUsername.Location = new System.Drawing.Point(50, 180);
            this.txtUsername.Size = new System.Drawing.Size(400, 45);
            this.txtUsername.BorderRadius = 8;
            this.txtUsername.PlaceholderText = "اسم المستخدم (admin)";
            this.txtUsername.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtUsername.RightToLeft = System.Windows.Forms.RightToLeft.Yes;

            // txtPassword
            this.txtPassword.Location = new System.Drawing.Point(50, 240);
            this.txtPassword.Size = new System.Drawing.Size(400, 45);
            this.txtPassword.BorderRadius = 8;
            this.txtPassword.PlaceholderText = "كلمة المرور (admin)";
            this.txtPassword.UseSystemPasswordChar = true;
            this.txtPassword.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtPassword.RightToLeft = System.Windows.Forms.RightToLeft.Yes;

            // lblError
            this.lblError.AutoSize = true;
            this.lblError.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblError.ForeColor = System.Drawing.Color.FromArgb(239, 68, 68); // Red color
            this.lblError.Location = new System.Drawing.Point(50, 290);
            this.lblError.Text = "اسم المستخدم أو كلمة المرور غير صحيحة";
            this.lblError.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.lblError.Visible = false;

            // btnLogin
            this.btnLogin.Location = new System.Drawing.Point(50, 320);
            this.btnLogin.Size = new System.Drawing.Size(400, 45);
            this.btnLogin.BorderRadius = 8;
            this.btnLogin.FillColor = System.Drawing.Color.FromArgb(37, 99, 235);
            this.btnLogin.ForeColor = System.Drawing.Color.White;
            this.btnLogin.Text = "تسجيل الدخول";
            this.btnLogin.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.btnLogin.Cursor = System.Windows.Forms.Cursors.Hand;

            // btnFacebook
            this.btnFacebook.Location = new System.Drawing.Point(50, 380);
            this.btnFacebook.Size = new System.Drawing.Size(190, 45);
            this.btnFacebook.BorderRadius = 8;
            this.btnFacebook.FillColor = System.Drawing.Color.White;
            this.btnFacebook.BorderColor = System.Drawing.Color.LightGray;
            this.btnFacebook.BorderThickness = 1;
            this.btnFacebook.ForeColor = System.Drawing.Color.Gray;
            this.btnFacebook.Text = "Facebook";
            this.btnFacebook.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnFacebook.Cursor = System.Windows.Forms.Cursors.Hand;

            // btnGoogle
            this.btnGoogle.Location = new System.Drawing.Point(260, 380);
            this.btnGoogle.Size = new System.Drawing.Size(190, 45);
            this.btnGoogle.BorderRadius = 8;
            this.btnGoogle.FillColor = System.Drawing.Color.White;
            this.btnGoogle.BorderColor = System.Drawing.Color.LightGray;
            this.btnGoogle.BorderThickness = 1;
            this.btnGoogle.ForeColor = System.Drawing.Color.Gray;
            this.btnGoogle.Text = "Google";
            this.btnGoogle.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnGoogle.Cursor = System.Windows.Forms.Cursors.Hand;

            // LoginForm
            this.ClientSize = new System.Drawing.Size(900, 550);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            // Right to Left handles mirrored layouts perfectly for Arabic
            this.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.RightToLeftLayout = true;
            this.Controls.Add(this.panelRight);
            this.Controls.Add(this.panelLeft);
            this.Text = "تسجيل الدخول";

            ((System.ComponentModel.ISupportInitialize)(this.picLogo)).EndInit();
            this.ResumeLayout(false);
        }
    }
}
