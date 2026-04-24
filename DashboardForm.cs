using System;
using System.Linq;
using System.Windows.Forms;
using LiveCharts;
using LiveCharts.Wpf;
using TransportManagement.Data;
using TransportManagement.Helpers;

namespace TransportManagement
{
    public partial class DashboardForm : Form
    {
        public DashboardForm()
        {
            InitializeComponent();
            LoadData();
            AttachEvents();
        }

        private void AttachEvents()
        {
            btnLogout.Click += (s, e) => 
            {
                this.Hide();
                new LoginForm().ShowDialog();
                this.Close();
            };
            btnBuses.Click += (s, e) => new BusManagementForm().ShowDialog();
            btnDrivers.Click += (s, e) => new DriverManagementForm().ShowDialog();
            btnRoutes.Click += (s, e) => new RouteManagementForm().ShowDialog();
            btnTrips.Click += (s, e) => new TripManagementForm().ShowDialog();
            btnTickets.Click += (s, e) => new TicketManagementForm().ShowDialog();
            btnOffices.Click += (s, e) => new OfficeManagementForm().ShowDialog();
            btnReports.Click += BtnReports_Click;
        }

        private void BtnReports_Click(object? sender, EventArgs e)
        {
            using (SaveFileDialog sfd = new SaveFileDialog())
            {
                sfd.Filter = "PDF Documents (*.pdf)|*.pdf";
                sfd.FileName = "TransportReport_" + DateTime.Now.ToString("yyyyMMdd_HHmm") + ".pdf";
                
                if (sfd.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        PdfReportGenerator.GenerateDashboardReport(sfd.FileName);
                        MessageBox.Show("تم تصدير التقرير بنجاح", "نجاح", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        
                        // Optionally open the PDF
                        System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo()
                        {
                            FileName = sfd.FileName,
                            UseShellExecute = true
                        });
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("حدث خطأ أثناء تصدير التقرير:\n" + ex.Message, "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        private void LoadData()
        {
            var stats = DataService.Instance.GetDashboardStats();

            // Populate Cards
            lblRevenueVal.Text = $"{stats.TotalRevenueThisMonth:N0} ر.س";
            lblTripsVal.Text = stats.TotalTripsThisMonth.ToString();
            lblBusesVal.Text = $"{stats.ActiveBuses} / {stats.TotalBuses}";
            lblDriversVal.Text = $"{stats.ActiveDrivers} / {stats.TotalDrivers}";

            // Populate Revenue Chart
            chartRevenue.Series = new SeriesCollection
            {
                new LineSeries
                {
                    Title = "الإيرادات",
                    Values = new ChartValues<double>(stats.MonthlyRevenue.Select(x => x.Item2)),
                    PointGeometrySize = 15,
                    StrokeThickness = 4,
                    Fill = new System.Windows.Media.SolidColorBrush(System.Windows.Media.Color.FromArgb(50, 37, 99, 235)),
                    Stroke = new System.Windows.Media.SolidColorBrush(System.Windows.Media.Color.FromRgb(37, 99, 235))
                }
            };

            chartRevenue.AxisX.Add(new Axis
            {
                Title = "الشهور",
                Labels = stats.MonthlyRevenue.Select(x => x.Item1).ToList()
            });

            chartRevenue.AxisY.Add(new Axis
            {
                Title = "ريال سعودي",
                LabelFormatter = value => value.ToString("N0")
            });

            // Populate Top Routes Chart
            SeriesCollection pieSeries = new SeriesCollection();
            foreach (var route in stats.TopRoutes)
            {
                pieSeries.Add(new PieSeries
                {
                    Title = route.Item1,
                    Values = new ChartValues<int> { route.Item2 },
                    DataLabels = true,
                    LabelPosition = PieLabelPosition.OutsideSlice
                });
            }
            chartRoutes.Series = pieSeries;
            chartRoutes.LegendLocation = LegendLocation.Bottom;
        }
    }
}
