using System;
using System.Drawing;
using System.Linq;
using System.Web.Mvc;
using BookStore.Models;
using Rotativa.MVC; // Keep ONLY Rotativa.MVC, do not import Rotativa if you encountered a conflict

namespace BookStore.Controllers
{
    public class PdfController : Controller
    {
        private readonly BookStoreEntities db = new BookStoreEntities();

        // Note: Use string id because OrderReceiptID is usually a string code;
        // if you use int in your database, change the parameter type accordingly.
        public ActionResult PrintReceiptPDF(string id)
        {
            var orderDetailsList = db.OrderReceiptDetails
                                     .Where(o => o.OrderReceiptID == id)
                                     .ToList();

            if (orderDetailsList == null || !orderDetailsList.Any())
                return HttpNotFound($"Order not found with ID: {id}.");

            var orderId = orderDetailsList.First().OrderReceiptID;

            // Use CustomSwitches to set page size, orientation, and margins (in millimeters)
            var switches = string.Join(" ",
                new[]
                {
                    "--page-size A4",
                    "--orientation Portrait",
                    "--margin-top 15mm",
                    "--margin-right 10mm",
                    "--margin-bottom 15mm",
                    "--margin-left 10mm",
                    "--disable-smart-shrinking"
                });

            return new ViewAsPdf("~/Views/Customer_HomePage/Customer_PrintPDF.cshtml", orderDetailsList)
            {
                FileName = $"Receipt_{orderId}.pdf",
                // You can also add: CustomSwitches = switches
            };
        }


        // === PDF Báo cáo doanh thu tháng ===
        public ActionResult PrintMonthlyReport(int month, int year)
        {
            // Lấy danh sách đơn hàng theo tháng/năm
            var orders = db.OrderReceipts
                .Where(o => o.OrderDate.HasValue &&
                            o.OrderDate.Value.Month == month &&
                            o.OrderDate.Value.Year == year &&
                            o.PaymentStatus == "Paid")
                .ToList();

            // Tổng doanh thu và số lượng đơn hàng
            var totalRevenue = orders.Sum(o => o.Price ?? 0);
            var totalOrders = orders.Count;

            // Khởi tạo ViewModel
            var reportModel = new AdminReportViewModel
            {
                ReportTitle = $"Sales Report - {month}/{year}",
                Orders = orders,
                TotalRevenue = totalRevenue,
                TotalOrders = totalOrders,
                GeneratedAt = DateTime.Now
            };

            // Cấu hình in PDF
            var switches = string.Join(" ", new[]
            {
                "--page-size A4",
                "--orientation Portrait",
                "--margin-top 15mm",
                "--margin-right 10mm",
                "--margin-bottom 15mm",
                "--margin-left 10mm",
                "--disable-smart-shrinking"
            });

            // Trả về PDF
            return new ViewAsPdf("Admin_PrintPDF_SaleReport", reportModel)
            {
                FileName = $"Sales_Report_{month}_{year}.pdf"
            };
        }

        // === PDF Báo cáo doanh thu năm ===
        public ActionResult PrintYearlyReport(int year)
        {
            // Lấy danh sách đơn hàng theo năm
            var orders = db.OrderReceipts
                .Where(o => o.OrderDate.HasValue &&
                            o.OrderDate.Value.Year == year &&
                            o.PaymentStatus == "Paid")
                .ToList();

            // Tính tổng doanh thu và số lượng đơn
            var totalRevenue = orders.Sum(o => o.Price ?? 0);
            var totalOrders = orders.Count;

            // Khởi tạo ViewModel
            var reportModel = new AdminReportViewModel
            {
                ReportTitle = $"Yearly Sales Report - {year}",
                Orders = orders,
                TotalRevenue = totalRevenue,
                TotalOrders = totalOrders,
                GeneratedAt = DateTime.Now
            };

            // Thiết lập định dạng PDF
            var switches = string.Join(" ", new[]
            {
                "--page-size A4",
                "--orientation Portrait",
                "--margin-top 15mm",
                "--margin-right 10mm",
                "--margin-bottom 15mm",
                "--margin-left 10mm",
                "--disable-smart-shrinking"
            });

            // Xuất PDF
            return new ViewAsPdf("Admin_PrintPDF_SaleReport", reportModel)
            {
                FileName = $"Sales_Report_{year}.pdf"
            };
        }
    }
}