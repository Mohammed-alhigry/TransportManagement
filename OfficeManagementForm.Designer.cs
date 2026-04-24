namespace TransportManagement
{
    partial class OfficeManagementForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.lblTitle = new System.Windows.Forms.Label();
            this.dgvOffices = new System.Windows.Forms.DataGridView();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            
            this.lblName = new System.Windows.Forms.Label();
            this.txtName = new Guna.UI2.WinForms.Guna2TextBox();
            
            this.lblAddress = new System.Windows.Forms.Label();
            this.txtAddress = new Guna.UI2.WinForms.Guna2TextBox();
            
            this.lblPhone = new System.Windows.Forms.Label();
            this.txtPhone = new Guna.UI2.WinForms.Guna2TextBox();
            
            this.lblEmail = new System.Windows.Forms.Label();
            this.txtEmail = new Guna.UI2.WinForms.Guna2TextBox();
            
            this.lblManager = new System.Windows.Forms.Label();
            this.txtManager = new Guna.UI2.WinForms.Guna2TextBox();
            
            this.chkIsActive = new Guna.UI2.WinForms.Guna2CheckBox();

            this.btnAdd = new Guna.UI2.WinForms.Guna2Button();
            this.btnUpdate = new Guna.UI2.WinForms.Guna2Button();
            this.btnDelete = new Guna.UI2.WinForms.Guna2Button();
            this.btnClear = new Guna.UI2.WinForms.Guna2Button();

            ((System.ComponentModel.ISupportInitialize)(this.dgvOffices)).BeginInit();
            this.groupBox1.SuspendLayout();
            this.SuspendLayout();

            // lblTitle
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblTitle.Location = new System.Drawing.Point(20, 20);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(142, 30);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "إدارة المكاتب والفروع";

            // dgvOffices
            this.dgvOffices.AllowUserToAddRows = false;
            this.dgvOffices.AllowUserToDeleteRows = false;
            this.dgvOffices.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvOffices.BackgroundColor = System.Drawing.Color.White;
            this.dgvOffices.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvOffices.Location = new System.Drawing.Point(20, 70);
            this.dgvOffices.Name = "dgvOffices";
            this.dgvOffices.ReadOnly = true;
            this.dgvOffices.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvOffices.Size = new System.Drawing.Size(650, 520);
            this.dgvOffices.TabIndex = 1;

            // groupBox1
            this.groupBox1.Controls.Add(this.lblName);
            this.groupBox1.Controls.Add(this.txtName);
            this.groupBox1.Controls.Add(this.lblAddress);
            this.groupBox1.Controls.Add(this.txtAddress);
            this.groupBox1.Controls.Add(this.lblPhone);
            this.groupBox1.Controls.Add(this.txtPhone);
            this.groupBox1.Controls.Add(this.lblEmail);
            this.groupBox1.Controls.Add(this.txtEmail);
            this.groupBox1.Controls.Add(this.lblManager);
            this.groupBox1.Controls.Add(this.txtManager);
            this.groupBox1.Controls.Add(this.chkIsActive);
            this.groupBox1.Controls.Add(this.btnAdd);
            this.groupBox1.Controls.Add(this.btnUpdate);
            this.groupBox1.Controls.Add(this.btnDelete);
            this.groupBox1.Controls.Add(this.btnClear);
            this.groupBox1.Location = new System.Drawing.Point(690, 60);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(420, 520);
            this.groupBox1.TabIndex = 2;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "بيانات المكتب";

            // Setup Labels and Inputs
            int currentY = 30;

            this.lblName.Location = new System.Drawing.Point(310, currentY);
            this.lblName.Text = "اسم الفرع:";
            this.lblName.AutoSize = true;
            this.txtName.Location = new System.Drawing.Point(20, currentY);
            this.txtName.Size = new System.Drawing.Size(280, 35);
            currentY += 40;

            this.lblAddress.Location = new System.Drawing.Point(310, currentY);
            this.lblAddress.Text = "العنوان:";
            this.lblAddress.AutoSize = true;
            this.txtAddress.Location = new System.Drawing.Point(20, currentY);
            this.txtAddress.Size = new System.Drawing.Size(280, 60);
            this.txtAddress.Multiline = true;
            currentY += 70;

            this.lblPhone.Location = new System.Drawing.Point(310, currentY);
            this.lblPhone.Text = "رقم الهاتف:";
            this.lblPhone.AutoSize = true;
            this.txtPhone.Location = new System.Drawing.Point(20, currentY);
            this.txtPhone.Size = new System.Drawing.Size(280, 35);
            currentY += 40;

            this.lblEmail.Location = new System.Drawing.Point(310, currentY);
            this.lblEmail.Text = "البريد الإلكتروني:";
            this.lblEmail.AutoSize = true;
            this.txtEmail.Location = new System.Drawing.Point(20, currentY);
            this.txtEmail.Size = new System.Drawing.Size(280, 35);
            currentY += 40;

            this.lblManager.Location = new System.Drawing.Point(310, currentY);
            this.lblManager.Text = "المدير:";
            this.lblManager.AutoSize = true;
            this.txtManager.Location = new System.Drawing.Point(20, currentY);
            this.txtManager.Size = new System.Drawing.Size(280, 35);
            currentY += 40;

            this.chkIsActive.Location = new System.Drawing.Point(20, currentY);
            this.chkIsActive.Text = "فرع نشط";
            this.chkIsActive.Checked = true;
            currentY += 50;

            // Buttons
            this.btnAdd.Location = new System.Drawing.Point(155, currentY);
            this.btnAdd.Size = new System.Drawing.Size(120, 35);
            this.btnAdd.Text = "إضافة";
            this.btnAdd.FillColor = System.Drawing.Color.FromArgb(34, 197, 94); // Green
            this.btnAdd.ForeColor = System.Drawing.Color.White;

            this.btnUpdate.Location = new System.Drawing.Point(20, currentY);
            this.btnUpdate.Size = new System.Drawing.Size(120, 35);
            this.btnUpdate.Text = "تعديل";
            this.btnUpdate.FillColor = System.Drawing.Color.FromArgb(59, 130, 246); // Blue
            this.btnUpdate.ForeColor = System.Drawing.Color.White;

            currentY += 45;

            this.btnDelete.Location = new System.Drawing.Point(155, currentY);
            this.btnDelete.Size = new System.Drawing.Size(120, 35);
            this.btnDelete.Text = "حذف";
            this.btnDelete.FillColor = System.Drawing.Color.FromArgb(239, 68, 68); // Red
            this.btnDelete.ForeColor = System.Drawing.Color.White;

            this.btnClear.Location = new System.Drawing.Point(20, currentY);
            this.btnClear.Size = new System.Drawing.Size(120, 35);
            this.btnClear.Text = "تفريغ";
            this.btnClear.FillColor = System.Drawing.Color.Gray;
            this.btnClear.ForeColor = System.Drawing.Color.White;

            // Form Properties
            this.ClientSize = new System.Drawing.Size(1150, 650);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.dgvOffices);
            this.Controls.Add(this.lblTitle);
            this.Name = "OfficeManagementForm";
            this.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.RightToLeftLayout = true;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "إدارة المكاتب والفروع";
            this.BackColor = System.Drawing.Color.FromArgb(248, 250, 252);

            ((System.ComponentModel.ISupportInitialize)(this.dgvOffices)).EndInit();
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.DataGridView dgvOffices;
        private System.Windows.Forms.GroupBox groupBox1;
        
        private System.Windows.Forms.Label lblName;
        private Guna.UI2.WinForms.Guna2TextBox txtName;
        
        private System.Windows.Forms.Label lblAddress;
        private Guna.UI2.WinForms.Guna2TextBox txtAddress;
        
        private System.Windows.Forms.Label lblPhone;
        private Guna.UI2.WinForms.Guna2TextBox txtPhone;
        
        private System.Windows.Forms.Label lblEmail;
        private Guna.UI2.WinForms.Guna2TextBox txtEmail;
        
        private System.Windows.Forms.Label lblManager;
        private Guna.UI2.WinForms.Guna2TextBox txtManager;
        
        private Guna.UI2.WinForms.Guna2CheckBox chkIsActive;

        private Guna.UI2.WinForms.Guna2Button btnAdd;
        private Guna.UI2.WinForms.Guna2Button btnUpdate;
        private Guna.UI2.WinForms.Guna2Button btnDelete;
        private Guna.UI2.WinForms.Guna2Button btnClear;
    }
}

