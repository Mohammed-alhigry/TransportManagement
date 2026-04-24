namespace TransportManagement
{
    partial class RouteManagementForm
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
            this.dgvRoutes = new System.Windows.Forms.DataGridView();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.lblCode = new System.Windows.Forms.Label();
            this.txtCode = new Guna.UI2.WinForms.Guna2TextBox();
            this.lblName = new System.Windows.Forms.Label();
            this.txtName = new Guna.UI2.WinForms.Guna2TextBox();
            this.lblStartStation = new System.Windows.Forms.Label();
            this.txtStartStation = new Guna.UI2.WinForms.Guna2TextBox();
            this.lblEndStation = new System.Windows.Forms.Label();
            this.txtEndStation = new Guna.UI2.WinForms.Guna2TextBox();
            this.lblDistance = new System.Windows.Forms.Label();
            this.txtDistance = new Guna.UI2.WinForms.Guna2TextBox();
            this.lblBasePrice = new System.Windows.Forms.Label();
            this.txtBasePrice = new Guna.UI2.WinForms.Guna2TextBox();
            this.chkIsActive = new Guna.UI2.WinForms.Guna2CheckBox();
            this.btnAdd = new Guna.UI2.WinForms.Guna2Button();
            this.btnUpdate = new Guna.UI2.WinForms.Guna2Button();
            this.btnDelete = new Guna.UI2.WinForms.Guna2Button();
            this.btnClear = new Guna.UI2.WinForms.Guna2Button();

            ((System.ComponentModel.ISupportInitialize)(this.dgvRoutes)).BeginInit();
            this.groupBox1.SuspendLayout();
            this.SuspendLayout();

            // lblTitle
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblTitle.Location = new System.Drawing.Point(20, 20);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(161, 30);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "إدارة المسارات";

            // dgvRoutes
            this.dgvRoutes.AllowUserToAddRows = false;
            this.dgvRoutes.AllowUserToDeleteRows = false;
            this.dgvRoutes.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvRoutes.BackgroundColor = System.Drawing.Color.White;
            this.dgvRoutes.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvRoutes.Location = new System.Drawing.Point(20, 70);
            this.dgvRoutes.Name = "dgvRoutes";
            this.dgvRoutes.ReadOnly = true;
            this.dgvRoutes.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvRoutes.Size = new System.Drawing.Size(650, 520);
            this.dgvRoutes.TabIndex = 1;

            // groupBox1
            this.groupBox1.Controls.Add(this.lblCode);
            this.groupBox1.Controls.Add(this.txtCode);
            this.groupBox1.Controls.Add(this.lblName);
            this.groupBox1.Controls.Add(this.txtName);
            this.groupBox1.Controls.Add(this.lblStartStation);
            this.groupBox1.Controls.Add(this.txtStartStation);
            this.groupBox1.Controls.Add(this.lblEndStation);
            this.groupBox1.Controls.Add(this.txtEndStation);
            this.groupBox1.Controls.Add(this.lblDistance);
            this.groupBox1.Controls.Add(this.txtDistance);
            this.groupBox1.Controls.Add(this.lblBasePrice);
            this.groupBox1.Controls.Add(this.txtBasePrice);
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
            this.groupBox1.Text = "بيانات المسار";

            // Setup Labels and TextBoxes
            int currentY = 30;

            this.lblCode.Location = new System.Drawing.Point(310, currentY);
            this.lblCode.Text = "رمز المسار:";
            this.lblCode.AutoSize = true;
            this.txtCode.Location = new System.Drawing.Point(20, currentY);
            this.txtCode.Size = new System.Drawing.Size(280, 35);
            currentY += 40;

            this.lblName.Location = new System.Drawing.Point(310, currentY);
            this.lblName.Text = "اسم المسار:";
            this.lblName.AutoSize = true;
            this.txtName.Location = new System.Drawing.Point(20, currentY);
            this.txtName.Size = new System.Drawing.Size(280, 35);
            currentY += 40;

            this.lblStartStation.Location = new System.Drawing.Point(310, currentY);
            this.lblStartStation.Text = "محطة الانطلاق:";
            this.lblStartStation.AutoSize = true;
            this.txtStartStation.Location = new System.Drawing.Point(20, currentY);
            this.txtStartStation.Size = new System.Drawing.Size(280, 35);
            currentY += 40;

            this.lblEndStation.Location = new System.Drawing.Point(310, currentY);
            this.lblEndStation.Text = "محطة الوصول:";
            this.lblEndStation.AutoSize = true;
            this.txtEndStation.Location = new System.Drawing.Point(20, currentY);
            this.txtEndStation.Size = new System.Drawing.Size(280, 35);
            currentY += 40;

            this.lblDistance.Location = new System.Drawing.Point(310, currentY);
            this.lblDistance.Text = "المسافة (كم):";
            this.lblDistance.AutoSize = true;
            this.txtDistance.Location = new System.Drawing.Point(20, currentY);
            this.txtDistance.Size = new System.Drawing.Size(280, 35);
            currentY += 40;

            this.lblBasePrice.Location = new System.Drawing.Point(310, currentY);
            this.lblBasePrice.Text = "السعر الأساسي:";
            this.lblBasePrice.AutoSize = true;
            this.txtBasePrice.Location = new System.Drawing.Point(20, currentY);
            this.txtBasePrice.Size = new System.Drawing.Size(280, 35);
            currentY += 40;

            this.chkIsActive.Location = new System.Drawing.Point(20, currentY);
            this.chkIsActive.Text = "مسار نشط";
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
            this.Controls.Add(this.dgvRoutes);
            this.Controls.Add(this.lblTitle);
            this.Name = "RouteManagementForm";
            this.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.RightToLeftLayout = true;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "إدارة المسارات والمحطات";
            this.BackColor = System.Drawing.Color.FromArgb(248, 250, 252);

            ((System.ComponentModel.ISupportInitialize)(this.dgvRoutes)).EndInit();
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.DataGridView dgvRoutes;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.Label lblCode;
        private Guna.UI2.WinForms.Guna2TextBox txtCode;
        private System.Windows.Forms.Label lblName;
        private Guna.UI2.WinForms.Guna2TextBox txtName;
        private System.Windows.Forms.Label lblStartStation;
        private Guna.UI2.WinForms.Guna2TextBox txtStartStation;
        private System.Windows.Forms.Label lblEndStation;
        private Guna.UI2.WinForms.Guna2TextBox txtEndStation;
        private System.Windows.Forms.Label lblDistance;
        private Guna.UI2.WinForms.Guna2TextBox txtDistance;
        private System.Windows.Forms.Label lblBasePrice;
        private Guna.UI2.WinForms.Guna2TextBox txtBasePrice;
        private Guna.UI2.WinForms.Guna2CheckBox chkIsActive;
        private Guna.UI2.WinForms.Guna2Button btnAdd;
        private Guna.UI2.WinForms.Guna2Button btnUpdate;
        private Guna.UI2.WinForms.Guna2Button btnDelete;
        private Guna.UI2.WinForms.Guna2Button btnClear;
    }
}

