using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using BookStore.Models;

namespace BookStore.Controllers
{
    public class Admin_HomePageController : Controller
    {
        private BookStoreEntities db = new BookStoreEntities();
        // GET: Admin_HomePage
        public ActionResult Admin_Home()
        {
            return View();
        }
        public ActionResult Admin_About()
        {
            return View();
        }
        public ActionResult Admin_Account()
        {
            if (Session["admin"] == null)
            {
                return RedirectToAction("Guest_Login", "Guest_HomePage");
            }

            var email = ((AdminAccount)Session["admin"]).AdminEmail;

            using (var db = new BookStoreEntities())
            {
                var data = (from aa in db.AdminAccounts
                            join a in db.Admins on aa.AdminEmail equals a.AdminEmail
                            where aa.AdminEmail == email
                            select new ViewAdminProfile
                            {
                                AdminEmail = aa.AdminEmail,
                                AdminName = a.AdminName,
                                AdminAddress = a.AdminAddress,
                                AdminPhoneNumber = a.AdminPhoneNumber,
                                Position = aa.Position,
                                AccountStatus = aa.AccountStatus
                            }).FirstOrDefault();

                return View(data);
            }
        }

        public ActionResult Admin_Category()
        {
            return View();
        }

        public ActionResult Admin_ManageCategory()
        {
            return View();
        }
        public ActionResult Admin_ManageInventory()
        {
            return View();
        }
        public ActionResult Admin_ManageReceiptOrderDetails()
        {
            return View();
        }

        public ActionResult Admin_Dashboard()
        {
            var model = new Admin_DashboardViewAllModel();

            // 📊 Thống kê tổng quan
            model.TotalCustomers = db.CustomerAccounts.Count();
            model.TotalOrders = db.OrderReceipts.Count();

            // 👉 Chỉ tính doanh thu từ đơn hàng "Delieveried"
            model.TotalRevenue = db.OrderReceiptDetails
                .Where(o => o.OrderReceiptStatus == "Delieveried")
                .Sum(o => (double?)o.Price) ?? 0;

            // 📚 Top 5 sách bán chạy
            model.PopularBooks = db.OrderReceiptDetails
                .GroupBy(o => o.BookTitle)
                .Select(g => new PopularBookViewModel
                {
                    BookTitle = g.Key,
                    Quantity = g.Sum(x => (int?)x.Quantity) ?? 0
                })
                .OrderByDescending(g => g.Quantity)
                .Take(5)
                .ToList();

            // 📅 Doanh thu theo tháng (Chart cột)
            var revenueByMonth = db.OrderReceiptDetails
                .Where(o => o.OrderDate.HasValue && o.OrderReceiptStatus == "Delieveried")
                .GroupBy(o => new { Year = o.OrderDate.Value.Year, Month = o.OrderDate.Value.Month })
                .Select(g => new
                {
                    Year = g.Key.Year,
                    Month = g.Key.Month,
                    Revenue = g.Sum(x => (double?)x.Price) ?? 0
                })
                .OrderBy(g => g.Year).ThenBy(g => g.Month)
                .ToList();

            ViewBag.RevenueLabels = string.Join(",", revenueByMonth.Select(r => $"'Tháng {r.Month}/{r.Year}'"));
            ViewBag.RevenueData = string.Join(",", revenueByMonth.Select(r => r.Revenue));

            // 📆 Doanh thu theo năm (Chart đường)
            var revenueByYear = db.OrderReceiptDetails
                .Where(o => o.OrderDate.HasValue && o.OrderReceiptStatus == "Delieveried")
                .GroupBy(o => o.OrderDate.Value.Year)
                .Select(g => new
                {
                    Year = g.Key,
                    Revenue = g.Sum(x => (double?)x.Price) ?? 0
                })
.OrderBy(g => g.Year)
                .ToList();

            ViewBag.RevenueYearLabels = string.Join(",", revenueByYear.Select(r => $"'Năm {r.Year}'"));
            ViewBag.RevenueYearData = string.Join(",", revenueByYear.Select(r => r.Revenue));

            // 🥧 Tỷ lệ trạng thái đơn hàng
            var orderStatusStats = db.OrderReceiptDetails
                .GroupBy(o => o.OrderReceiptStatus)
                .Select(g => new
                {
                    Status = g.Key,
                    Count = g.Count()
                })
                .ToList();

            ViewBag.OrderStatusLabels = string.Join(",", orderStatusStats.Select(s => $"'{s.Status}'"));
            ViewBag.OrderStatusData = string.Join(",", orderStatusStats.Select(s => s.Count));

            // 📚 Top 5 sách bán chạy (Pie chart)
            ViewBag.TopBooksLabels = string.Join(",", model.PopularBooks.Select(b => $"'{b.BookTitle}'"));
            ViewBag.TopBooksData = string.Join(",", model.PopularBooks.Select(b => b.Quantity));

            return View(model);
        }

        // ✅ Manage Orders
        public ActionResult Admin_ManageReceiptOrders()
        {
            var orders = db.OrderReceiptDetails
                .Select(d => new Admin_OrderProcessingViewModel
                {
                    OrderReceiptDetailsID = d.OrderReceiptDetailsID,
                    OrderReceiptID = d.OrderReceipt.OrderReceiptID,
                    CustomerName = d.CustomerAccount.Customer.CustomerName,
                    BookTitle = d.BookTitle,
                    Quantity = d.Quantity,
                    Price = d.Price,
                    OrderDate = d.OrderDate,
                    Status = d.OrderReceiptStatus
                })
                .ToList();

            return View(orders);
        }

        [HttpPost]
        public ActionResult UpdateOrderStatus(string id, string newStatus)
        {
            var orderDetail = db.OrderReceiptDetails.FirstOrDefault(x => x.OrderReceiptDetailsID == id);
            if (orderDetail != null)
            {
                orderDetail.OrderReceiptStatus = newStatus;

                // ✅ cập nhật bảng OrderReceipt đồng bộ
                var orderReceipt = db.OrderReceipts.FirstOrDefault(x => x.OrderReceiptID == orderDetail.OrderReceiptDetailsID);
                if (orderReceipt != null)
                {
                    orderReceipt.OrderReceiptStatus = newStatus;
                }

                db.SaveChanges();
            }
            return RedirectToAction("Admin_ManageReceiptOrders");
        }

        [HttpPost]
        public ActionResult RefundOrder(string id)
        {
            var orderDetail = db.OrderReceiptDetails.FirstOrDefault(x => x.OrderReceiptDetailsID == id);
            if (orderDetail != null)
            {
                orderDetail.OrderReceiptStatus = "Refunded";

                // ✅ cập nhật bảng OrderReceipt đồng bộ
                var orderReceipt = db.OrderReceipts.FirstOrDefault(x => x.OrderReceiptID == orderDetail.OrderReceiptDetailsID);
                if (orderReceipt != null)
                {
                    orderReceipt.OrderReceiptStatus = "Refunded";
                }

                db.SaveChanges();
            }
            return RedirectToAction("Admin_ManageReceiptOrders");
        }

        // ✅ Customer Management
        public ActionResult Admin_ManageCustomerAccount()
        {
            var customers = db.CustomerAccounts
                .Select(c => new Admin_CustomerManagementViewModel
                {
                    CustomerID = c.CustomerID,
                    CustomerName = c.Customer != null ? c.Customer.CustomerName : "",
                    CustomerEmail = c.CustomerEmail,
                    CustomerPhoneNumber = c.Customer != null ? c.Customer.CustomerPhoneNumber : "",
                    AccountStatus = c.AccountStatus
                })
                .OrderBy(c => c.CustomerName)
                .ToList();

            return View(customers); // 👉 dùng Admin_ManageCustomerAccount.cshtml
        }

        public ActionResult Admin_CustomerDetails(string id)
        {
            if (string.IsNullOrEmpty(id)) return RedirectToAction("Admin_ManageCustomerAccount");

            var acc = db.CustomerAccounts.FirstOrDefault(c => c.CustomerID == id);
            if (acc == null) return HttpNotFound();

            var vm = new Admin_CustomerDetailViewModel
            {
                CustomerID = acc.CustomerID,
                CustomerName = acc.Customer != null ? acc.Customer.CustomerName : "",
                CustomerEmail = acc.CustomerEmail,
                CustomerPhoneNumber = acc.Customer != null ? acc.Customer.CustomerPhoneNumber : "",
                CustomerAddress = acc.Customer != null ? acc.Customer.CustomerAddress : "",
                AccountStatus = acc.AccountStatus,
                Orders = db.OrderReceiptDetails
                            .Where(d => d.CustomerID == acc.CustomerID)
                            .OrderByDescending(d => d.OrderDate)
                            .Select(d => new Admin_OrderHistoryViewModel
                            {
                                OrderReceiptID = d.OrderReceiptDetailsID,
                                OrderDate = d.OrderDate,
                                PaymentMethod = d.PaymentMethod,
                                Status = d.OrderReceiptStatus,
                                TotalPrice = d.Price ?? 0
                            })
                            .ToList()
            };

            return View("Admin_CustomerDetails", vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult UpdateCustomerStatus(string id, string newStatus)
        {
            if (string.IsNullOrEmpty(id)) return RedirectToAction("Admin_ManageCustomerAccount");

            var acc = db.CustomerAccounts.FirstOrDefault(c => c.CustomerID == id);
            if (acc != null)
            {
                acc.AccountStatus = newStatus;
                db.SaveChanges();
            }
            return RedirectToAction("Admin_ManageCustomerAccount");
        }
    }
}