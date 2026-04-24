namespace TransportManagement
{
    partial class TicketManagementForm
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
            this.dgvTickets = new System.Windows.Forms.DataGridView();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            
            this.lblTicketNumber = new System.Windows.Forms.Label();
            this.txtTicketNumber = new Guna.UI2.WinForms.Guna2TextBox();
            
            this.lblPassenger = new System.Windows.Forms.Label();
            this.txtPassengerName = new Guna.UI2.WinForms.Guna2TextBox();
            
            this.lblRoute = new System.Windows.Forms.Label();
            this.cmbRoute = new Guna.UI2.WinForms.Guna2ComboBox();
            
            this.lblType = new System.Windows.Forms.Label();
            this.cmbType = new Guna.UI2.WinForms.Guna2ComboBox();
            
            this.lblPrice = new System.Windows.Forms.Label();
            this.txtPrice = new Guna.UI2.WinForms.Guna2TextBox();
            
            this.lblValidUntil = new System.Windows.Forms.Label();
            this.dtpValidUntil = new Guna.UI2.WinForms.Guna2DateTimePicker();
            
            this.chkIsUsed = new Guna.UI2.WinForms.Guna2CheckBox();

            this.btnAdd = new Guna.UI2.WinForms.Guna2Button();
            this.btnUpdate = new Guna.UI2.WinForms.Guna2Button();
            this.btnDelete = new Guna.UI2.WinForms.Guna2Button();
            this.btnClear = new Guna.UI2.WinForms.Guna2Button();

            ((System.ComponentModel.ISupportInitialize)(this.dgvTickets)).BeginInit();
            this.groupBox1.SuspendLayout();
            this.SuspendLayout();

            // lblTitle
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblTitle.Location = new System.Drawing.Point(20, 20);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(127, 30);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "إدارة التذاكر";

            // dgvTickets
            this.dgvTickets.AllowUserToAddRows = false;
            this.dgvTickets.AllowUserToDeleteRows = false;
            this.dgvTickets.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvTickets.BackgroundColor = System.Drawing.Color.White;
            this.dgvTickets.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvTickets.Location = new System.Drawing.Point(20, 70);
            this.dgvTickets.Name = "dgvTickets";
            this.dgvTickets.ReadOnly = true;
            this.dgvTickets.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvTickets.Size = new System.Drawing.Size(650, 520);
            this.dgvTickets.TabIndex = 1;

            // groupBox1
            this.groupBox1.Controls.Add(this.lblTicketNumber);
            this.groupBox1.Controls.Add(this.txtTicketNumber);
            this.groupBox1.Controls.Add(this.lblPassenger);
            this.groupBox1.Controls.Add(this.txtPassengerName);
            this.groupBox1.Controls.Add(this.lblRoute);
            this.groupBox1.Controls.Add(this.cmbRoute);
            this.groupBox1.Controls.Add(this.lblType);
            this.groupBox1.Controls.Add(this.cmbType);
            this.groupBox1.Controls.Add(this.lblPrice);
            this.groupBox1.Controls.Add(this.txtPrice);
            this.groupBox1.Controls.Add(this.lblValidUntil);
            this.groupBox1.Controls.Add(this.dtpValidUntil);
            this.groupBox1.Controls.Add(this.chkIsUsed);
            this.groupBox1.Controls.Add(this.btnAdd);
            this.groupBox1.Controls.Add(this.btnUpdate);
            this.groupBox1.Controls.Add(this.btnDelete);
            this.groupBox1.Controls.Add(this.btnClear);
            this.groupBox1.Location = new System.Drawing.Point(690, 60);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(420, 520);
            this.groupBox1.TabIndex = 2;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "بيانات التذكرة";

            // Setup Labels and Inputs
            int currentY = 30;

            this.lblTicketNumber.Location = new System.Drawing.Point(310, currentY);
            this.lblTicketNumber.Text = "رقم التذكرة:";
            this.lblTicketNumber.AutoSize = true;
            this.txtTicketNumber.Location = new System.Drawing.Point(20, currentY);
            this.txtTicketNumber.Size = new System.Drawing.Size(280, 35);
            currentY += 40;

            this.lblPassenger.Location = new System.Drawing.Point(310, currentY);
            this.lblPassenger.Text = "اسم الراكب:";
            this.lblPassenger.AutoSize = true;
            this.txtPassengerName.Location = new System.Drawing.Point(20, currentY);
            this.txtPassengerName.Size = new System.Drawing.Size(280, 35);
            currentY += 40;

            this.lblRoute.Location = new System.Drawing.Point(310, currentY);
            this.lblRoute.Text = "المسار:";
            this.lblRoute.AutoSize = true;
            this.cmbRoute.Location = new System.Drawing.Point(20, currentY);
            this.cmbRoute.Size = new System.Drawing.Size(280, 35);
            currentY += 40;

            this.lblType.Location = new System.Drawing.Point(310, currentY);
            this.lblType.Text = "نوع التذكرة:";
            this.lblType.AutoSize = true;
            this.cmbType.Location = new System.Drawing.Point(20, currentY);
            this.cmbType.Size = new System.Drawing.Size(280, 35);
            currentY += 40;

            this.lblPrice.Location = new System.Drawing.Point(310, currentY);
            this.lblPrice.Text = "السعر:";
            this.lblPrice.AutoSize = true;
            this.txtPrice.Location = new System.Drawing.Point(20, currentY);
            this.txtPrice.Size = new System.Drawing.Size(280, 35);
            currentY += 40;

            this.lblValidUntil.Location = new System.Drawing.Point(310, currentY);
            this.lblValidUntil.Text = "صالح حتى:";
            this.lblValidUntil.AutoSize = true;
            this.dtpValidUntil.Location = new System.Drawing.Point(20, currentY);
            this.dtpValidUntil.Size = new System.Drawing.Size(280, 35);
            this.dtpValidUntil.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpValidUntil.ShowCheckBox = true;
            this.dtpValidUntil.Checked = false;
            currentY += 40;

            this.chkIsUsed.Location = new System.Drawing.Point(20, currentY);
            this.chkIsUsed.Text = "تم استخدام التذكرة";
            currentY += 50;

            // Buttons
            this.btnAdd.Location = new System.Drawing.Point(155, currentY);
            this.btnAdd.Size = new System.Drawing.Size(120, 35);
            this.btnAdd.Text = "إصدار";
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
            this.Controls.Add(this.dgvTickets);
            this.Controls.Add(this.lblTitle);
            this.Name = "TicketManagementForm";
            this.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.RightToLeftLayout = true;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "إدارة التذاكر والحجوزات";
            this.BackColor = System.Drawing.Color.FromArgb(248, 250, 252);

            ((System.ComponentModel.ISupportInitialize)(this.dgvTickets)).EndInit();
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.DataGridView dgvTickets;
        private System.Windows.Forms.GroupBox groupBox1;
        
        private System.Windows.Forms.Label lblTicketNumber;
        private Guna.UI2.WinForms.Guna2TextBox txtTicketNumber;
        
        private System.Windows.Forms.Label lblPassenger;
        private Guna.UI2.WinForms.Guna2TextBox txtPassengerName;
        
        private System.Windows.Forms.Label lblRoute;
        private Guna.UI2.WinForms.Guna2ComboBox cmbRoute;
        
        private System.Windows.Forms.Label lblType;
        private Guna.UI2.WinForms.Guna2ComboBox cmbType;
        
        private System.Windows.Forms.Label lblPrice;
        private Guna.UI2.WinForms.Guna2TextBox txtPrice;
        
        private System.Windows.Forms.Label lblValidUntil;
        private Guna.UI2.WinForms.Guna2DateTimePicker dtpValidUntil;
        
        private Guna.UI2.WinForms.Guna2CheckBox chkIsUsed;

        private Guna.UI2.WinForms.Guna2Button btnAdd;
        private Guna.UI2.WinForms.Guna2Button btnUpdate;
        private Guna.UI2.WinForms.Guna2Button btnDelete;
        private Guna.UI2.WinForms.Guna2Button btnClear;
    }
}

