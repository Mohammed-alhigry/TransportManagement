namespace TransportManagement
{
    partial class TripManagementForm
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
            this.dgvTrips = new System.Windows.Forms.DataGridView();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            
            this.lblRoute = new System.Windows.Forms.Label();
            this.cmbRoute = new Guna.UI2.WinForms.Guna2ComboBox();
            
            this.lblBus = new System.Windows.Forms.Label();
            this.cmbBus = new Guna.UI2.WinForms.Guna2ComboBox();
            
            this.lblDriver = new System.Windows.Forms.Label();
            this.cmbDriver = new Guna.UI2.WinForms.Guna2ComboBox();
            
            this.lblDeparture = new System.Windows.Forms.Label();
            this.dtpDeparture = new Guna.UI2.WinForms.Guna2DateTimePicker();
            
            this.lblArrival = new System.Windows.Forms.Label();
            this.dtpArrival = new Guna.UI2.WinForms.Guna2DateTimePicker();
            
            this.lblStatus = new System.Windows.Forms.Label();
            this.cmbStatus = new Guna.UI2.WinForms.Guna2ComboBox();
            
            this.lblPassengers = new System.Windows.Forms.Label();
            this.txtPassengers = new Guna.UI2.WinForms.Guna2TextBox();
            
            this.lblRevenue = new System.Windows.Forms.Label();
            this.txtRevenue = new Guna.UI2.WinForms.Guna2TextBox();
            
            this.lblNotes = new System.Windows.Forms.Label();
            this.txtNotes = new Guna.UI2.WinForms.Guna2TextBox();

            this.btnAdd = new Guna.UI2.WinForms.Guna2Button();
            this.btnUpdate = new Guna.UI2.WinForms.Guna2Button();
            this.btnDelete = new Guna.UI2.WinForms.Guna2Button();
            this.btnClear = new Guna.UI2.WinForms.Guna2Button();

            ((System.ComponentModel.ISupportInitialize)(this.dgvTrips)).BeginInit();
            this.groupBox1.SuspendLayout();
            this.SuspendLayout();

            // lblTitle
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblTitle.Location = new System.Drawing.Point(20, 20);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(130, 30);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "إدارة الرحلات";

            // dgvTrips
            this.dgvTrips.AllowUserToAddRows = false;
            this.dgvTrips.AllowUserToDeleteRows = false;
            this.dgvTrips.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvTrips.BackgroundColor = System.Drawing.Color.White;
            this.dgvTrips.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvTrips.Location = new System.Drawing.Point(20, 70);
            this.dgvTrips.Name = "dgvTrips";
            this.dgvTrips.ReadOnly = true;
            this.dgvTrips.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvTrips.Size = new System.Drawing.Size(650, 580);
            this.dgvTrips.TabIndex = 1;

            // groupBox1
            this.groupBox1.Controls.Add(this.lblRoute);
            this.groupBox1.Controls.Add(this.cmbRoute);
            this.groupBox1.Controls.Add(this.lblBus);
            this.groupBox1.Controls.Add(this.cmbBus);
            this.groupBox1.Controls.Add(this.lblDriver);
            this.groupBox1.Controls.Add(this.cmbDriver);
            this.groupBox1.Controls.Add(this.lblDeparture);
            this.groupBox1.Controls.Add(this.dtpDeparture);
            this.groupBox1.Controls.Add(this.lblArrival);
            this.groupBox1.Controls.Add(this.dtpArrival);
            this.groupBox1.Controls.Add(this.lblStatus);
            this.groupBox1.Controls.Add(this.cmbStatus);
            this.groupBox1.Controls.Add(this.lblPassengers);
            this.groupBox1.Controls.Add(this.txtPassengers);
            this.groupBox1.Controls.Add(this.lblRevenue);
            this.groupBox1.Controls.Add(this.txtRevenue);
            this.groupBox1.Controls.Add(this.lblNotes);
            this.groupBox1.Controls.Add(this.txtNotes);
            this.groupBox1.Controls.Add(this.btnAdd);
            this.groupBox1.Controls.Add(this.btnUpdate);
            this.groupBox1.Controls.Add(this.btnDelete);
            this.groupBox1.Controls.Add(this.btnClear);
            this.groupBox1.Location = new System.Drawing.Point(690, 60);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(420, 590);
            this.groupBox1.TabIndex = 2;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "بيانات الرحلة";

            // Setup Labels and Inputs
            int currentY = 30;

            this.lblRoute.Location = new System.Drawing.Point(310, currentY);
            this.lblRoute.Text = "المسار:";
            this.lblRoute.AutoSize = true;
            this.cmbRoute.Location = new System.Drawing.Point(20, currentY);
            this.cmbRoute.Size = new System.Drawing.Size(280, 35);
            currentY += 40;

            this.lblBus.Location = new System.Drawing.Point(310, currentY);
            this.lblBus.Text = "الحافلة:";
            this.lblBus.AutoSize = true;
            this.cmbBus.Location = new System.Drawing.Point(20, currentY);
            this.cmbBus.Size = new System.Drawing.Size(280, 35);
            currentY += 40;

            this.lblDriver.Location = new System.Drawing.Point(310, currentY);
            this.lblDriver.Text = "السائق:";
            this.lblDriver.AutoSize = true;
            this.cmbDriver.Location = new System.Drawing.Point(20, currentY);
            this.cmbDriver.Size = new System.Drawing.Size(280, 35);
            currentY += 40;

            this.lblDeparture.Location = new System.Drawing.Point(310, currentY);
            this.lblDeparture.Text = "الانطلاق:";
            this.lblDeparture.AutoSize = true;
            this.dtpDeparture.Location = new System.Drawing.Point(20, currentY);
            this.dtpDeparture.Size = new System.Drawing.Size(280, 35);
            this.dtpDeparture.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            currentY += 40;

            this.lblArrival.Location = new System.Drawing.Point(310, currentY);
            this.lblArrival.Text = "الوصول:";
            this.lblArrival.AutoSize = true;
            this.dtpArrival.Location = new System.Drawing.Point(20, currentY);
            this.dtpArrival.Size = new System.Drawing.Size(280, 35);
            this.dtpArrival.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpArrival.ShowCheckBox = true;
            currentY += 40;

            this.lblStatus.Location = new System.Drawing.Point(310, currentY);
            this.lblStatus.Text = "الحالة:";
            this.lblStatus.AutoSize = true;
            this.cmbStatus.Location = new System.Drawing.Point(20, currentY);
            this.cmbStatus.Size = new System.Drawing.Size(280, 35);
            currentY += 40;

            this.lblPassengers.Location = new System.Drawing.Point(310, currentY);
            this.lblPassengers.Text = "عدد الركاب:";
            this.lblPassengers.AutoSize = true;
            this.txtPassengers.Location = new System.Drawing.Point(20, currentY);
            this.txtPassengers.Size = new System.Drawing.Size(280, 35);
            currentY += 40;

            this.lblRevenue.Location = new System.Drawing.Point(310, currentY);
            this.lblRevenue.Text = "الإيراد:";
            this.lblRevenue.AutoSize = true;
            this.txtRevenue.Location = new System.Drawing.Point(20, currentY);
            this.txtRevenue.Size = new System.Drawing.Size(280, 35);
            currentY += 40;

            this.lblNotes.Location = new System.Drawing.Point(310, currentY);
            this.lblNotes.Text = "ملاحظات:";
            this.lblNotes.AutoSize = true;
            this.txtNotes.Location = new System.Drawing.Point(20, currentY);
            this.txtNotes.Size = new System.Drawing.Size(280, 60);
            this.txtNotes.Multiline = true;
            currentY += 70;

            // Buttons
            this.btnAdd.Location = new System.Drawing.Point(170, currentY);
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

            this.btnDelete.Location = new System.Drawing.Point(170, currentY);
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
            this.ClientSize = new System.Drawing.Size(1150, 680);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.dgvTrips);
            this.Controls.Add(this.lblTitle);
            this.Name = "TripManagementForm";
            this.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.RightToLeftLayout = true;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "إدارة الرحلات";
            this.BackColor = System.Drawing.Color.FromArgb(248, 250, 252);

            ((System.ComponentModel.ISupportInitialize)(this.dgvTrips)).EndInit();
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.DataGridView dgvTrips;
        private System.Windows.Forms.GroupBox groupBox1;
        
        private System.Windows.Forms.Label lblRoute;
        private Guna.UI2.WinForms.Guna2ComboBox cmbRoute;
        
        private System.Windows.Forms.Label lblBus;
        private Guna.UI2.WinForms.Guna2ComboBox cmbBus;
        
        private System.Windows.Forms.Label lblDriver;
        private Guna.UI2.WinForms.Guna2ComboBox cmbDriver;
        
        private System.Windows.Forms.Label lblDeparture;
        private Guna.UI2.WinForms.Guna2DateTimePicker dtpDeparture;
        
        private System.Windows.Forms.Label lblArrival;
        private Guna.UI2.WinForms.Guna2DateTimePicker dtpArrival;
        
        private System.Windows.Forms.Label lblStatus;
        private Guna.UI2.WinForms.Guna2ComboBox cmbStatus;
        
        private System.Windows.Forms.Label lblPassengers;
        private Guna.UI2.WinForms.Guna2TextBox txtPassengers;
        
        private System.Windows.Forms.Label lblRevenue;
        private Guna.UI2.WinForms.Guna2TextBox txtRevenue;
        
        private System.Windows.Forms.Label lblNotes;
        private Guna.UI2.WinForms.Guna2TextBox txtNotes;

        private Guna.UI2.WinForms.Guna2Button btnAdd;
        private Guna.UI2.WinForms.Guna2Button btnUpdate;
        private Guna.UI2.WinForms.Guna2Button btnDelete;
        private Guna.UI2.WinForms.Guna2Button btnClear;
    }
}

