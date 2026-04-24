namespace TransportManagement
{
    partial class BusManagementForm
    {
        private System.ComponentModel.IContainer components = null;
        private Guna.UI2.WinForms.Guna2Panel panelHeader;
        private System.Windows.Forms.Label lblTitle;
        private Guna.UI2.WinForms.Guna2ControlBox controlClose;
        
        private Guna.UI2.WinForms.Guna2DataGridView dgvBuses;
        private System.Windows.Forms.GroupBox gbDetails;
        
        private Guna.UI2.WinForms.Guna2TextBox txtPlateNumber;
        private Guna.UI2.WinForms.Guna2TextBox txtBrand;
        private Guna.UI2.WinForms.Guna2TextBox txtModel;
        private Guna.UI2.WinForms.Guna2TextBox txtCapacity;
        private Guna.UI2.WinForms.Guna2ComboBox cmbStatus;
        
        private Guna.UI2.WinForms.Guna2Button btnAdd;
        private Guna.UI2.WinForms.Guna2Button btnUpdate;
        private Guna.UI2.WinForms.Guna2Button btnDelete;
        private Guna.UI2.WinForms.Guna2Button btnClear;

        private Guna.UI2.WinForms.Guna2DragControl dragControl;
        private Guna.UI2.WinForms.Guna2Elipse elipse;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            
            this.panelHeader = new Guna.UI2.WinForms.Guna2Panel();
            this.lblTitle = new System.Windows.Forms.Label();
            this.controlClose = new Guna.UI2.WinForms.Guna2ControlBox();
            
            this.dgvBuses = new Guna.UI2.WinForms.Guna2DataGridView();
            this.gbDetails = new System.Windows.Forms.GroupBox();
            
            this.txtPlateNumber = new Guna.UI2.WinForms.Guna2TextBox();
            this.txtBrand = new Guna.UI2.WinForms.Guna2TextBox();
            this.txtModel = new Guna.UI2.WinForms.Guna2TextBox();
            this.txtCapacity = new Guna.UI2.WinForms.Guna2TextBox();
            this.cmbStatus = new Guna.UI2.WinForms.Guna2ComboBox();
            
            this.btnAdd = new Guna.UI2.WinForms.Guna2Button();
            this.btnUpdate = new Guna.UI2.WinForms.Guna2Button();
            this.btnDelete = new Guna.UI2.WinForms.Guna2Button();
            this.btnClear = new Guna.UI2.WinForms.Guna2Button();

            this.dragControl = new Guna.UI2.WinForms.Guna2DragControl(this.components);
            this.elipse = new Guna.UI2.WinForms.Guna2Elipse(this.components);

            this.gbDetails.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvBuses)).BeginInit();
            this.SuspendLayout();

            // elipse
            this.elipse.TargetControl = this;
            this.elipse.BorderRadius = 15;

            // dragControl
            this.dragControl.TargetControl = this.panelHeader;

            // panelHeader
            this.panelHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelHeader.Height = 60;
            this.panelHeader.FillColor = System.Drawing.Color.FromArgb(37, 99, 235);
            this.panelHeader.Controls.Add(this.lblTitle);
            this.panelHeader.Controls.Add(this.controlClose);

            // lblTitle
            this.lblTitle.Text = "إدارة الحافلات";
            this.lblTitle.ForeColor = System.Drawing.Color.White;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblTitle.AutoSize = true;
            this.lblTitle.Location = new System.Drawing.Point(20, 15);
            this.lblTitle.BackColor = System.Drawing.Color.Transparent;

            // controlClose
            this.controlClose.Anchor = (System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right);
            this.controlClose.Location = new System.Drawing.Point(950, 15);
            this.controlClose.Size = new System.Drawing.Size(30, 30);
            this.controlClose.FillColor = System.Drawing.Color.Transparent;
            this.controlClose.IconColor = System.Drawing.Color.White;

            // gbDetails
            this.gbDetails.Text = "تفاصيل الحافلة";
            this.gbDetails.Location = new System.Drawing.Point(20, 80);
            this.gbDetails.Size = new System.Drawing.Size(350, 500);
            this.gbDetails.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.gbDetails.RightToLeft = System.Windows.Forms.RightToLeft.Yes;

            // TextBoxes
            int yPos = 40;
            var controls = new System.Windows.Forms.Control[] { txtPlateNumber, txtBrand, txtModel, txtCapacity, cmbStatus };
            var placeholders = new[] { "رقم اللوحة", "الشركة المصنعة", "الموديل", "السعة (مثال: 50)" };

            for(int i = 0; i < 4; i++)
            {
                var txt = (Guna.UI2.WinForms.Guna2TextBox)controls[i];
                txt.Location = new System.Drawing.Point(20, yPos);
                txt.Size = new System.Drawing.Size(310, 45);
                txt.BorderRadius = 6;
                txt.PlaceholderText = placeholders[i];
                txt.Font = new System.Drawing.Font("Segoe UI", 10F);
                this.gbDetails.Controls.Add(txt);
                yPos += 60;
            }

            // cmbStatus
            this.cmbStatus.Location = new System.Drawing.Point(20, yPos);
            this.cmbStatus.Size = new System.Drawing.Size(310, 45);
            this.cmbStatus.BorderRadius = 6;
            this.cmbStatus.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.cmbStatus.Items.AddRange(new object[] { "Active", "Maintenance", "OutOfService" });
            this.cmbStatus.SelectedIndex = 0;
            this.gbDetails.Controls.Add(this.cmbStatus);

            yPos += 70;

            // Buttons setup
            var btns = new[] { btnAdd, btnUpdate, btnDelete, btnClear };
            var btnTexts = new[] { "إضافة", "تعديل", "حذف", "تفريغ الحقول" };
            var btnColors = new[] { 
                System.Drawing.Color.FromArgb(16, 185, 129), // Success Green
                System.Drawing.Color.FromArgb(37, 99, 235),  // Primary Blue
                System.Drawing.Color.FromArgb(239, 68, 68),  // Error Red
                System.Drawing.Color.Gray 
            };

            for (int i = 0; i < 4; i++)
            {
                btns[i].Location = new System.Drawing.Point(20, yPos);
                btns[i].Size = new System.Drawing.Size(150, 45);
                btns[i].BorderRadius = 6;
                btns[i].Text = btnTexts[i];
                btns[i].FillColor = btnColors[i];
                btns[i].ForeColor = System.Drawing.Color.White;
                btns[i].Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
                btns[i].Cursor = System.Windows.Forms.Cursors.Hand;
                this.gbDetails.Controls.Add(btns[i]);
                
                if (i % 2 != 0) yPos += 55; // Next row after 2 buttons
                else btns[i].Location = new System.Drawing.Point(180, yPos); // Second column
            }

            // dgvBuses
            this.dgvBuses.Location = new System.Drawing.Point(390, 90);
            this.dgvBuses.Size = new System.Drawing.Size(590, 490);
            this.dgvBuses.BackgroundColor = System.Drawing.Color.White;
            this.dgvBuses.AllowUserToAddRows = false;
            this.dgvBuses.ReadOnly = true;
            this.dgvBuses.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvBuses.ThemeStyle.HeaderStyle.BackColor = System.Drawing.Color.FromArgb(37, 99, 235);
            this.dgvBuses.ThemeStyle.HeaderStyle.ForeColor = System.Drawing.Color.White;
            this.dgvBuses.ThemeStyle.HeaderStyle.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.dgvBuses.RowTemplate.Height = 40;
            this.dgvBuses.RightToLeft = System.Windows.Forms.RightToLeft.Yes;

            // Form
            this.ClientSize = new System.Drawing.Size(1000, 600);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.BackColor = System.Drawing.Color.FromArgb(248, 250, 252);
            this.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.RightToLeftLayout = true;
            
            this.Controls.Add(this.dgvBuses);
            this.Controls.Add(this.gbDetails);
            this.Controls.Add(this.panelHeader);

            ((System.ComponentModel.ISupportInitialize)(this.dgvBuses)).EndInit();
            this.gbDetails.ResumeLayout(false);
            this.ResumeLayout(false);
        }
    }
}
