namespace TransportManagement
{
    partial class DashboardForm
    {
        private System.ComponentModel.IContainer components = null;

        private Guna.UI2.WinForms.Guna2Panel panelSidebar;
        private Guna.UI2.WinForms.Guna2Panel panelHeader;
        private Guna.UI2.WinForms.Guna2Panel panelDesktop;
        private Guna.UI2.WinForms.Guna2DragControl dragControl;

        private System.Windows.Forms.Label lblBrand;
        private Guna.UI2.WinForms.Guna2Button btnDashboard;
        private Guna.UI2.WinForms.Guna2Button btnBuses;
        private Guna.UI2.WinForms.Guna2Button btnDrivers;
        private Guna.UI2.WinForms.Guna2Button btnRoutes;
        private Guna.UI2.WinForms.Guna2Button btnTrips;
        private Guna.UI2.WinForms.Guna2Button btnTickets;
        private Guna.UI2.WinForms.Guna2Button btnOffices;
        private Guna.UI2.WinForms.Guna2Button btnReports;
        private Guna.UI2.WinForms.Guna2Button btnLogout;
        
        private Guna.UI2.WinForms.Guna2ControlBox controlClose;
        private Guna.UI2.WinForms.Guna2ControlBox controlMax;
        private Guna.UI2.WinForms.Guna2ControlBox controlMin;
        private System.Windows.Forms.Label lblTitle;

        // Cards
        private Guna.UI2.WinForms.Guna2Panel cardRevenue;
        private System.Windows.Forms.Label lblRevenueVal;
        private System.Windows.Forms.Label lblRevenueTitle;

        private Guna.UI2.WinForms.Guna2Panel cardTrips;
        private System.Windows.Forms.Label lblTripsVal;
        private System.Windows.Forms.Label lblTripsTitle;

        private Guna.UI2.WinForms.Guna2Panel cardBuses;
        private System.Windows.Forms.Label lblBusesVal;
        private System.Windows.Forms.Label lblBusesTitle;

        private Guna.UI2.WinForms.Guna2Panel cardDrivers;
        private System.Windows.Forms.Label lblDriversVal;
        private System.Windows.Forms.Label lblDriversTitle;

        private LiveCharts.WinForms.CartesianChart chartRevenue;
        private LiveCharts.WinForms.PieChart chartRoutes;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.panelSidebar = new Guna.UI2.WinForms.Guna2Panel();
            this.panelHeader = new Guna.UI2.WinForms.Guna2Panel();
            this.panelDesktop = new Guna.UI2.WinForms.Guna2Panel();
            this.dragControl = new Guna.UI2.WinForms.Guna2DragControl(this.components);
            
            this.lblBrand = new System.Windows.Forms.Label();
            this.btnDashboard = new Guna.UI2.WinForms.Guna2Button();
            this.btnBuses = new Guna.UI2.WinForms.Guna2Button();
            this.btnDrivers = new Guna.UI2.WinForms.Guna2Button();
            this.btnRoutes = new Guna.UI2.WinForms.Guna2Button();
            this.btnTrips = new Guna.UI2.WinForms.Guna2Button();
            this.btnTickets = new Guna.UI2.WinForms.Guna2Button();
            this.btnOffices = new Guna.UI2.WinForms.Guna2Button();
            this.btnReports = new Guna.UI2.WinForms.Guna2Button();
            this.btnLogout = new Guna.UI2.WinForms.Guna2Button();
            
            this.controlClose = new Guna.UI2.WinForms.Guna2ControlBox();
            this.controlMax = new Guna.UI2.WinForms.Guna2ControlBox();
            this.controlMin = new Guna.UI2.WinForms.Guna2ControlBox();
            this.lblTitle = new System.Windows.Forms.Label();
            
            this.cardRevenue = new Guna.UI2.WinForms.Guna2Panel();
            this.lblRevenueVal = new System.Windows.Forms.Label();
            this.lblRevenueTitle = new System.Windows.Forms.Label();
            
            this.cardTrips = new Guna.UI2.WinForms.Guna2Panel();
            this.lblTripsVal = new System.Windows.Forms.Label();
            this.lblTripsTitle = new System.Windows.Forms.Label();
            
            this.cardBuses = new Guna.UI2.WinForms.Guna2Panel();
            this.lblBusesVal = new System.Windows.Forms.Label();
            this.lblBusesTitle = new System.Windows.Forms.Label();
            
            this.cardDrivers = new Guna.UI2.WinForms.Guna2Panel();
            this.lblDriversVal = new System.Windows.Forms.Label();
            this.lblDriversTitle = new System.Windows.Forms.Label();

            this.chartRevenue = new LiveCharts.WinForms.CartesianChart();
            this.chartRoutes = new LiveCharts.WinForms.PieChart();

            this.SuspendLayout();

            // DragControl
            this.dragControl.TargetControl = this.panelHeader;
            
            // Sidebar
            this.panelSidebar.Dock = System.Windows.Forms.DockStyle.Left;
            this.panelSidebar.Width = 250;
            this.panelSidebar.FillColor = System.Drawing.Color.FromArgb(15, 23, 42); // Very dark slate
            this.panelSidebar.Controls.Add(this.lblBrand);
            this.panelSidebar.Controls.Add(this.btnDashboard);
            this.panelSidebar.Controls.Add(this.btnBuses);
            this.panelSidebar.Controls.Add(this.btnDrivers);
            this.panelSidebar.Controls.Add(this.btnRoutes);
            this.panelSidebar.Controls.Add(this.btnTrips);
            this.panelSidebar.Controls.Add(this.btnTickets);
            this.panelSidebar.Controls.Add(this.btnOffices);
            this.panelSidebar.Controls.Add(this.btnReports);
            this.panelSidebar.Controls.Add(this.btnLogout);
            
            // Brand
            this.lblBrand.Text = "نظام النقل العام";
            this.lblBrand.ForeColor = System.Drawing.Color.White;
            this.lblBrand.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblBrand.Location = new System.Drawing.Point(0, 20);
            this.lblBrand.Size = new System.Drawing.Size(250, 50);
            this.lblBrand.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblBrand.BackColor = System.Drawing.Color.Transparent;

            // Buttons (Sidebar)
            int btnY = 100;
            var buttons = new[] { btnDashboard, btnBuses, btnDrivers, btnRoutes, btnTrips, btnTickets, btnOffices, btnReports, btnLogout };
            var texts = new[] { "لوحة التحكم", "إدارة الحافلات", "إدارة السائقين", "إدارة المسارات", "إدارة الرحلات", "إدارة التذاكر", "إدارة المكاتب", "تصدير تقرير PDF", "تسجيل الخروج" };
            for(int i=0; i<9; i++)
            {
                buttons[i].Location = new System.Drawing.Point(10, btnY);
                buttons[i].Size = new System.Drawing.Size(230, 45);
                buttons[i].BorderRadius = 8;
                buttons[i].FillColor = System.Drawing.Color.Transparent;
                buttons[i].ForeColor = System.Drawing.Color.White;
                buttons[i].Font = new System.Drawing.Font("Segoe UI", 12F);
                buttons[i].Text = texts[i];
                buttons[i].TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
                buttons[i].Cursor = System.Windows.Forms.Cursors.Hand;
                btnY += 50;
                if(i == 7) btnY = 620; // Push logout to bottom
            }
            this.btnDashboard.FillColor = System.Drawing.Color.FromArgb(37, 99, 235); // Active state

            // Header
            this.panelHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelHeader.Height = 60;
            this.panelHeader.FillColor = System.Drawing.Color.White;
            this.panelHeader.Controls.Add(this.lblTitle);
            this.panelHeader.Controls.Add(this.controlClose);
            this.panelHeader.Controls.Add(this.controlMax);
            this.panelHeader.Controls.Add(this.controlMin);

            this.lblTitle.Text = "نظرة عامة";
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblTitle.Location = new System.Drawing.Point(20, 15);
            this.lblTitle.AutoSize = true;
            this.lblTitle.BackColor = System.Drawing.Color.Transparent;
            this.lblTitle.ForeColor = System.Drawing.Color.Black;

            this.controlClose.Anchor = (System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right);
            this.controlClose.Location = new System.Drawing.Point(910, 15);
            this.controlClose.Size = new System.Drawing.Size(30, 30);
            this.controlClose.FillColor = System.Drawing.Color.Transparent;
            this.controlClose.IconColor = System.Drawing.Color.Gray;

            this.controlMax.Anchor = (System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right);
            this.controlMax.ControlBoxType = Guna.UI2.WinForms.Enums.ControlBoxType.MaximizeBox;
            this.controlMax.Location = new System.Drawing.Point(870, 15);
            this.controlMax.Size = new System.Drawing.Size(30, 30);
            this.controlMax.FillColor = System.Drawing.Color.Transparent;
            this.controlMax.IconColor = System.Drawing.Color.Gray;

            this.controlMin.Anchor = (System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right);
            this.controlMin.ControlBoxType = Guna.UI2.WinForms.Enums.ControlBoxType.MinimizeBox;
            this.controlMin.Location = new System.Drawing.Point(830, 15);
            this.controlMin.Size = new System.Drawing.Size(30, 30);
            this.controlMin.FillColor = System.Drawing.Color.Transparent;
            this.controlMin.IconColor = System.Drawing.Color.Gray;

            // Desktop
            this.panelDesktop.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelDesktop.BackColor = System.Drawing.Color.FromArgb(248, 250, 252); // Light bg
            this.panelDesktop.Controls.Add(this.cardRevenue);
            this.panelDesktop.Controls.Add(this.cardTrips);
            this.panelDesktop.Controls.Add(this.cardBuses);
            this.panelDesktop.Controls.Add(this.cardDrivers);
            this.panelDesktop.Controls.Add(this.chartRevenue);
            this.panelDesktop.Controls.Add(this.chartRoutes);

            // Setup Cards Method
            SetupCard(this.cardRevenue, this.lblRevenueTitle, this.lblRevenueVal, "الإيرادات الشهرية", "0", 30, 30);
            SetupCard(this.cardTrips, this.lblTripsTitle, this.lblTripsVal, "إجمالي الرحلات", "0", 250, 30);
            SetupCard(this.cardBuses, this.lblBusesTitle, this.lblBusesVal, "الحافلات (متاحة/كل)", "0", 470, 30);
            SetupCard(this.cardDrivers, this.lblDriversTitle, this.lblDriversVal, "السائقين (متاح/كل)", "0", 690, 30);

            // Chart Revenue
            this.chartRevenue.Location = new System.Drawing.Point(30, 180);
            this.chartRevenue.Size = new System.Drawing.Size(560, 480);
            this.chartRevenue.Anchor = (System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right | System.Windows.Forms.AnchorStyles.Bottom);
            this.chartRevenue.BackColor = System.Drawing.Color.White;

            // Chart Routes
            this.chartRoutes.Location = new System.Drawing.Point(620, 180);
            this.chartRoutes.Size = new System.Drawing.Size(300, 480);
            this.chartRoutes.Anchor = (System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right | System.Windows.Forms.AnchorStyles.Bottom);
            this.chartRoutes.BackColor = System.Drawing.Color.White;

            // Form
            this.ClientSize = new System.Drawing.Size(1200, 700);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.RightToLeftLayout = true;
            this.Controls.Add(this.panelDesktop);
            this.Controls.Add(this.panelHeader);
            this.Controls.Add(this.panelSidebar);
            this.Text = "لوحة التحكم";

            this.ResumeLayout(false);
        }

        private void SetupCard(Guna.UI2.WinForms.Guna2Panel card, System.Windows.Forms.Label lblTitle, System.Windows.Forms.Label lblVal, string title, string val, int x, int y)
        {
            card.Location = new System.Drawing.Point(x, y);
            card.Size = new System.Drawing.Size(200, 120);
            card.BorderRadius = 10;
            card.FillColor = System.Drawing.Color.White;
            card.ShadowDecoration.Enabled = true;
            card.ShadowDecoration.Shadow = new System.Windows.Forms.Padding(5);
            card.ShadowDecoration.Depth = 10;

            lblTitle.Text = title;
            lblTitle.Font = new System.Drawing.Font("Segoe UI", 11F);
            lblTitle.ForeColor = System.Drawing.Color.Gray;
            lblTitle.Location = new System.Drawing.Point(10, 20);
            lblTitle.AutoSize = true;
            lblTitle.BackColor = System.Drawing.Color.Transparent;

            lblVal.Text = val;
            lblVal.Font = new System.Drawing.Font("Segoe UI", 20F, System.Drawing.FontStyle.Bold);
            lblVal.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            lblVal.Location = new System.Drawing.Point(10, 60);
            lblVal.AutoSize = true;
            lblVal.BackColor = System.Drawing.Color.Transparent;

            card.Controls.Add(lblTitle);
            card.Controls.Add(lblVal);
        }
    }
}
