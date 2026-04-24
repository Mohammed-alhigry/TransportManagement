using System;
using System.IO;
using iTextSharp.text;
using iTextSharp.text.pdf;
using TransportManagement.Data;

namespace TransportManagement.Helpers
{
    public class PdfReportGenerator
    {
        public static void GenerateDashboardReport(string filePath)
        {
            // Initialize document
            Document document = new Document(PageSize.A4, 50, 50, 50, 50);
            PdfWriter writer = PdfWriter.GetInstance(document, new FileStream(filePath, FileMode.Create));
            
            document.Open();

            // Setup Arabic Font (Tahoma is available on Windows)
            string fontPath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Fonts), "tahoma.ttf");
            BaseFont bf = BaseFont.CreateFont(fontPath, BaseFont.IDENTITY_H, BaseFont.EMBEDDED);
            iTextSharp.text.Font titleFont = new iTextSharp.text.Font(bf, 22, iTextSharp.text.Font.BOLD, new BaseColor(37, 99, 235)); // Primary Blue
            iTextSharp.text.Font headerFont = new iTextSharp.text.Font(bf, 12, iTextSharp.text.Font.BOLD, BaseColor.WHITE);
            iTextSharp.text.Font normalFont = new iTextSharp.text.Font(bf, 12, iTextSharp.text.Font.NORMAL, BaseColor.BLACK);
            iTextSharp.text.Font statTitleFont = new iTextSharp.text.Font(bf, 12, iTextSharp.text.Font.NORMAL, BaseColor.DARK_GRAY);
            iTextSharp.text.Font statValueFont = new iTextSharp.text.Font(bf, 14, iTextSharp.text.Font.BOLD, BaseColor.BLACK);

            // Add Header
            PdfPTable headerTable = new PdfPTable(1);
            headerTable.WidthPercentage = 100;
            headerTable.RunDirection = PdfWriter.RUN_DIRECTION_RTL;
            
            PdfPCell titleCell = new PdfPCell(new Phrase("التقرير الشامل لنظام النقل العام", titleFont));
            titleCell.Border = iTextSharp.text.Rectangle.NO_BORDER;
            titleCell.HorizontalAlignment = Element.ALIGN_CENTER;
            titleCell.PaddingBottom = 20;
            headerTable.AddCell(titleCell);
            
            PdfPCell dateCell = new PdfPCell(new Phrase("تاريخ التقرير: " + DateTime.Now.ToString("yyyy/MM/dd HH:mm"), normalFont));
            dateCell.Border = iTextSharp.text.Rectangle.NO_BORDER;
            dateCell.HorizontalAlignment = Element.ALIGN_RIGHT;
            dateCell.PaddingBottom = 30;
            headerTable.AddCell(dateCell);

            document.Add(headerTable);

            // Add Stats
            var stats = DataService.Instance.GetDashboardStats();
            
            PdfPTable statsTable = new PdfPTable(4); // 2 rows, 2 cols (each stat takes 2 cells: title & value)
            statsTable.WidthPercentage = 100;
            statsTable.RunDirection = PdfWriter.RUN_DIRECTION_RTL;
            statsTable.SpacingAfter = 40;

            // Row 1
            AddStat(statsTable, "إجمالي الإيرادات:", $"{stats.TotalRevenueThisMonth:N0} ريال", statTitleFont, statValueFont);
            AddStat(statsTable, "إجمالي الرحلات:", $"{stats.TotalTripsThisMonth}", statTitleFont, statValueFont);
            
            // Row 2
            AddStat(statsTable, "الحافلات المتاحة:", $"{stats.ActiveBuses} من أصل {stats.TotalBuses}", statTitleFont, statValueFont);
            AddStat(statsTable, "السائقين المتاحين:", $"{stats.ActiveDrivers} من أصل {stats.TotalDrivers}", statTitleFont, statValueFont);

            document.Add(statsTable);

            // Add Buses Table Title
            PdfPTable listTitleTable = new PdfPTable(1);
            listTitleTable.WidthPercentage = 100;
            listTitleTable.RunDirection = PdfWriter.RUN_DIRECTION_RTL;
            PdfPCell listTitleCell = new PdfPCell(new Phrase("تفاصيل أسطول الحافلات", new iTextSharp.text.Font(bf, 16, iTextSharp.text.Font.BOLD, BaseColor.BLACK)));
            listTitleCell.Border = iTextSharp.text.Rectangle.NO_BORDER;
            listTitleCell.PaddingBottom = 15;
            listTitleTable.AddCell(listTitleCell);
            document.Add(listTitleTable);

            // Add Buses Data Table
            PdfPTable dataTable = new PdfPTable(4);
            dataTable.WidthPercentage = 100;
            dataTable.RunDirection = PdfWriter.RUN_DIRECTION_RTL;
            dataTable.SetWidths(new float[] { 1f, 1f, 2f, 1f });

            // Headers (added left-to-right from an RTL perspective means they will appear correctly)
            string[] headers = { "الرقم", "رقم اللوحة", "الشركة المصنعة", "الحالة" };
            foreach (var h in headers)
            {
                PdfPCell cell = new PdfPCell(new Phrase(h, headerFont));
                cell.BackgroundColor = new BaseColor(37, 99, 235); // Primary Blue
                cell.HorizontalAlignment = Element.ALIGN_CENTER;
                cell.Padding = 10;
                dataTable.AddCell(cell);
            }

            // Data rows
            foreach (var bus in DataService.Instance.Buses)
            {
                dataTable.AddCell(CreateDataCell(bus.Id.ToString(), normalFont));
                dataTable.AddCell(CreateDataCell(bus.PlateNumber, normalFont));
                dataTable.AddCell(CreateDataCell(bus.Brand, normalFont));
                dataTable.AddCell(CreateDataCell(bus.Status.ToString(), normalFont));
            }

            document.Add(dataTable);
            document.Close();
        }

        private static void AddStat(PdfPTable table, string title, string value, iTextSharp.text.Font titleFont, iTextSharp.text.Font valueFont)
        {
            // Title Cell
            PdfPCell titleCell = new PdfPCell(new Phrase(title, titleFont));
            titleCell.Padding = 10;
            titleCell.BorderColor = new BaseColor(200, 200, 200);
            titleCell.BackgroundColor = new BaseColor(245, 247, 250);
            titleCell.HorizontalAlignment = Element.ALIGN_RIGHT;
            table.AddCell(titleCell);

            // Value Cell
            PdfPCell valueCell = new PdfPCell(new Phrase(value, valueFont));
            valueCell.Padding = 10;
            valueCell.BorderColor = new BaseColor(200, 200, 200);
            valueCell.HorizontalAlignment = Element.ALIGN_RIGHT;
            table.AddCell(valueCell);
        }

        private static PdfPCell CreateDataCell(string text, iTextSharp.text.Font font)
        {
            PdfPCell cell = new PdfPCell(new Phrase(text, font));
            cell.HorizontalAlignment = Element.ALIGN_CENTER;
            cell.VerticalAlignment = Element.ALIGN_MIDDLE;
            cell.Padding = 8;
            cell.BorderColor = new BaseColor(200, 200, 200);
            return cell;
        }
    }
}
