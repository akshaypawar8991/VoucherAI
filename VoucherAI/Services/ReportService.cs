using ClosedXML.Excel;
using VoucherAI.Models;

namespace VoucherAI.Services
{
    public class ReportService
    {
        public byte[] GenerateExcel(List<VoucherRecord> data)
        {
            using var workbook = new XLWorkbook();
            var sheet = workbook.Worksheets.Add("Voucher Report");

            // ── Header Row ──
            sheet.Cell(1, 1).Value = "Sr No";
            sheet.Cell(1, 2).Value = "Voucher DID";
            sheet.Cell(1, 3).Value = "Employee Name";
            sheet.Cell(1, 4).Value = "Department";
            sheet.Cell(1, 5).Value = "Location";
            sheet.Cell(1, 6).Value = "Voucher Type";
            sheet.Cell(1, 7).Value = "Status";
            sheet.Cell(1, 8).Value = "Total Amount";
            sheet.Cell(1, 9).Value = "Approved By";
            sheet.Cell(1, 10).Value = "Voucher Date";
            sheet.Cell(1, 11).Value = "Submitted Date";

            // ── Header Style ──
            var headerRange = sheet.Range("A1:K1");
            headerRange.Style.Font.Bold = true;
            headerRange.Style.Font.FontColor = XLColor.White;
            headerRange.Style.Fill.BackgroundColor =
                XLColor.FromHtml("#4472C4");
            headerRange.Style.Alignment.Horizontal =
                XLAlignmentHorizontalValues.Center;

            // ── Data Rows ──
            for (int i = 0; i < data.Count; i++)
            {
                int row = i + 2;

                sheet.Cell(row, 1).Value = i + 1;
                sheet.Cell(row, 2).Value =
                    data[i].VoucherDID ?? "-";
                sheet.Cell(row, 3).Value =
                    data[i].EmployeeName ?? "-";
                sheet.Cell(row, 4).Value =
                    data[i].EmployeeDepartment ?? "-";
                sheet.Cell(row, 5).Value =
                    data[i].EmployeeLocation ?? "-";
                sheet.Cell(row, 6).Value =
                    data[i].VoucherType ?? "-";
                sheet.Cell(row, 7).Value =
                    data[i].VoucherStatus ?? "-";
                sheet.Cell(row, 8).Value =
                    data[i].TotalAmount ?? "0";
                sheet.Cell(row, 9).Value =
                    data[i].ApprovedName ?? "-";
                sheet.Cell(row, 10).Value =
                    data[i].VoucherDate.HasValue
                    ? data[i].VoucherDate.Value
                        .ToString("dd/MM/yyyy")
                    : "-";
                sheet.Cell(row, 11).Value =
                    data[i].VoucherSubmittedDate ?? "-";

                // Alternate row color
                if (i % 2 == 0)
                {
                    sheet.Row(row).Style.Fill.BackgroundColor =
                        XLColor.FromHtml("#EBF3FF");
                }
            }

            // ── Status Color ──
            for (int i = 0; i < data.Count; i++)
            {
                int row = i + 2;
                var statusCell = sheet.Cell(row, 7);
                var status = data[i].VoucherStatus ?? "";

                if (status == "Approved" ||
                    status == "Auditor Approved")
                {
                    statusCell.Style.Font.FontColor = XLColor.Green;
                    statusCell.Style.Font.Bold = true;
                }
                else if (status == "Rejected" ||
                         status == "Auditor Rejected" ||
                         status == "Canceled")
                {
                    statusCell.Style.Font.FontColor = XLColor.Red;
                    statusCell.Style.Font.Bold = true;
                }
                else if (status == "Submitted" ||
                         status == "Process" ||
                         status == "Settlement Pending" ||
                         status == "Acknowledgement Pending")
                {
                    statusCell.Style.Font.FontColor = XLColor.Orange;
                    statusCell.Style.Font.Bold = true;
                }
                else if (status == "Closed" ||
                         status == "Month Expired Voucher")
                {
                    statusCell.Style.Font.FontColor = XLColor.Gray;
                    statusCell.Style.Font.Bold = true;
                }
                else if (status == "Open")
                {
                    statusCell.Style.Font.FontColor = XLColor.Blue;
                    statusCell.Style.Font.Bold = true;
                }
            }

            // ── Summary ──
            int summaryRow = data.Count + 3;
            sheet.Cell(summaryRow, 1).Value = "Total Records:";
            sheet.Cell(summaryRow, 2).Value = data.Count;
            sheet.Cell(summaryRow, 1).Style.Font.Bold = true;

            // ── Auto fit ──
            sheet.Columns().AdjustToContents();

            // ── Save ──
            var tempPath = Path.Combine(
                Path.GetTempPath(),
                $"VoucherReport_{Guid.NewGuid()}.xlsx");

            workbook.SaveAs(tempPath);
            var bytes = System.IO.File.ReadAllBytes(tempPath);
            System.IO.File.Delete(tempPath);

            return bytes;
        }
    }
}