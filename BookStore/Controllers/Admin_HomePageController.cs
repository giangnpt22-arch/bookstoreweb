using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Data.Entity.SqlServer;
using System.IO;
using System.Linq;
using System.Text;
using System.Web;
using System.Web.Mvc;
using BookStore.HomeViewModels;
using BookStore.Models;

namespace BookStore.Controllers
{
    public class Admin_HomePageController : Controller
    {
        // 🔹 Use your main EF context
        private readonly BookStoreEntities db = new BookStoreEntities();

        // =====================================================
        #region 🟢 COMMON UTILITIES
        // =====================================================
        private AdminAccount GetLoggedInCustomer()
        {
            return Session["Admin"] as AdminAccount;
        }

        private ActionResult RedirectIfNotLoggedIn()
        {
            if (Session["Admin"] == null)
            {
                return RedirectToAction("Guest_Login", "Guest_HomePage");
            }
            return null;
        }
        #endregion

        // =====================================================
        #region 🏠 HOME
        // =====================================================
        [HttpGet]
        public ActionResult Admin_Home()
        {
            var loginCheck = RedirectIfNotLoggedIn();
            if (loginCheck != null) return loginCheck;

            var account = GetLoggedInCustomer();
            var admin = db.Admins.FirstOrDefault(c => c.AdminEmail == account.AdminEmail);
            ViewBag.AdminName = admin?.AdminName ?? account.AdminEmail;

            // Get active banners
            var banners = db.Banners
                            .Where(b => b.IsActive ?? false)
                            .ToList();

            // Get active promotions
            var promotions = db.PromotionalContents
                               .Where(p => p.IsActive ?? false)
                               .ToList();

            // Create combined ViewModel
            var model = new HomeViewModel
            {
                Banners = banners,
                Promotions = promotions,
                Books = db.Books.Include("BookCategory").ToList()
            };

            return View(model);
        }
        #endregion

        public ActionResult Admin_About()
        {
            if (Session["Admin"] == null)
            {
                return RedirectToAction("Guest_Login", "Guest_HomePage");
            }
            return View();
        }
        // =====================================================
        #region 👤 ACCOUNT MANAGEMENT
        // =====================================================
        public ActionResult Admin_Account()
        {
            var loginCheck = RedirectIfNotLoggedIn();
            if (loginCheck != null) return loginCheck;

            var account = GetLoggedInCustomer();
            if (account == null)
                return RedirectToAction("Guest_Login", "Guest_HomePage");

            var email = account.AdminEmail;
            var data = (from aa in db.AdminAccounts
                        join a in db.Admins on aa.AdminEmail equals a.AdminEmail
                        where aa.AdminEmail == email
                        select new ViewAdminProfile
                        {
                            AdminID = aa.AdminID,
                            AdminEmail = aa.AdminEmail,
                            AdminName = a.AdminName,
                            AdminAddress = a.AdminAddress,
                            AdminPhoneNumber = a.AdminPhoneNumber,
                            Position = aa.Position,
                            AccountStatus = aa.AccountStatus
                        }).FirstOrDefault();

            return View(data);
        }

        [HttpGet]
        public ActionResult Admin_Account_EditInformation(string id)
        {
            var loginCheck = RedirectIfNotLoggedIn();
            if (loginCheck != null) return loginCheck;

            var account = db.AdminAccounts.FirstOrDefault(aa => aa.AdminID == id);
            if (account == null) return HttpNotFound();

            var admin = db.Admins.FirstOrDefault(a => a.AdminEmail == account.AdminEmail);
            if (admin == null) return HttpNotFound();

            var model = new ViewAdminProfile
            {
                AdminID = account.AdminID,
                AdminEmail = account.AdminEmail,
                AdminName = admin.AdminName,
                AdminAddress = admin.AdminAddress,
                AdminPhoneNumber = admin.AdminPhoneNumber,
                AdminPassword = account.AdminPassword
            };

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Admin_Account_EditInformation(ViewAdminProfile model)
        {
            var loginCheck = RedirectIfNotLoggedIn();
            if (loginCheck != null) return loginCheck;

            if (!ModelState.IsValid) return View(model);

            var account = db.AdminAccounts.FirstOrDefault(aa => aa.AdminID == model.AdminID);
            var admin = db.Admins.FirstOrDefault(a => a.AdminEmail == account.AdminEmail);

            if (account == null || admin == null) return HttpNotFound();

            // Update profile info
            admin.AdminName = model.AdminName;
            admin.AdminAddress = model.AdminAddress;
            admin.AdminPhoneNumber = model.AdminPhoneNumber;

            // ✅ Update password if user entered new one
            if (!string.IsNullOrEmpty(model.AdminPassword))
            {
                account.AdminPassword = GetMD5(model.AdminPassword); // mã hóa giống ForgotPassword
            }

            db.SaveChanges();

            TempData["SuccessMessage"] = "Your information has been updated successfully!";
            return RedirectToAction("Admin_Account");
        }
        #endregion
        // ==========================
        // 🔒 Hash password using MD5
        // ==========================
        private string GetMD5(string input)
        {
            using (var md5 = System.Security.Cryptography.MD5.Create())
            {
                byte[] inputBytes = System.Text.Encoding.UTF8.GetBytes(input);
                byte[] hashBytes = md5.ComputeHash(inputBytes);

                StringBuilder sb = new StringBuilder();
                for (int i = 0; i < hashBytes.Length; i++)
                {
                    sb.Append(hashBytes[i].ToString("x2"));
                }
                return sb.ToString();
            }
        }

        public ActionResult Admin_Category()
        {
            if (Session["Admin"] == null)
            {
                return RedirectToAction("Guest_Login", "Guest_HomePage");
            }
            return View();
        }

        public ActionResult Admin_ManageCategories()
        {
            if (Session["Admin"] == null)
            {
                return RedirectToAction("Guest_Login", "Guest_HomePage");
            }
            var categories = db.BookCategories.ToList();
            return View("Admin_ManageCategories", categories);
        }
        public ActionResult Admin_ManageCategories_CreateCategory() => View("Admin_ManageCategories_CreateCategory");

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Admin_ManageCategories_CreateCategory(BookCategory model)
        {
            if (ModelState.IsValid)
            {
                db.BookCategories.Add(model);
                db.SaveChanges();
                return RedirectToAction("Admin_ManageCategories");
            }
            return View("Admin_ManageCategories_CreateCategory", model);
        }

        public ActionResult Admin_ManageCategories_EditCategory(string id)
        {
            var category = db.BookCategories.Find(id);
            if (category == null) return HttpNotFound();
            return View("Admin_ManageCategories_EditCategory", category);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Admin_ManageCategories_EditCategory(BookCategory model)
        {
            if (ModelState.IsValid)
            {
                db.Entry(model).State = System.Data.Entity.EntityState.Modified;
                db.SaveChanges();
                return RedirectToAction("Admin_ManageCategories");
            }
            return View("Admin_ManageCategories_EditCategory", model);
        }

        public ActionResult Admin_DeleteCategory(string id)
        {
            var category = db.BookCategories.Find(id);
            if (category != null)
            {
                db.BookCategories.Remove(category);
                db.SaveChanges();
            }
            return RedirectToAction("Admin_ManageCategories");
        }

        public ActionResult Admin_Dashboard()
        {
            if (Session["Admin"] == null)
            {
                return RedirectToAction("Guest_Login", "Guest_HomePage");
            }

            var model = new Admin_AllDashboardViewModel();

            // 📊 Thống kê tổng quan
            model.TotalCustomers = db.CustomerAccounts.Count();
            model.TotalOrders = db.OrderReceipts.Count();

            // 👉 Chỉ tính doanh thu từ đơn hàng "Delivered"
            model.TotalRevenue = db.OrderReceiptDetails
                .Where(o => o.OrderReceiptStatus == "Delivered")
                .Sum(o => (double?)o.Price) ?? 0;

            // 📚 Top 10 Book bán chạy
            model.PopularBooks = db.OrderReceiptDetails
                .GroupBy(o => o.BookTitle)
                .Select(g => new PopularBookViewModel
                {
                    BookTitle = g.Key,
                    Quantity = g.Sum(x => (int?)x.Quantity) ?? 0
                })
                .OrderByDescending(g => g.Quantity)
                .Take(10)
                .ToList();

            // 📅 Doanh thu theo tháng
            var revenueByMonth = db.OrderReceiptDetails
                .Where(o => o.OrderDate.HasValue && o.OrderReceiptStatus == "Delivered")
                .GroupBy(o => new { Year = o.OrderDate.Value.Year, Month = o.OrderDate.Value.Month })
                .Select(g => new
                {
                    Year = g.Key.Year,
                    Month = g.Key.Month,
                    Revenue = g.Sum(x => (double?)x.Price) ?? 0
                })
                .OrderBy(g => g.Year).ThenBy(g => g.Month)
                .ToList();

            ViewBag.RevenueLabels = string.Join(",", revenueByMonth.Select(r => $"'Month {r.Month}/{r.Year}'"));
            ViewBag.RevenueData = string.Join(",", revenueByMonth.Select(r => r.Revenue));

            // 📆 Doanh thu theo Year
            var revenueByYear = db.OrderReceiptDetails
                .Where(o => o.OrderDate.HasValue && o.OrderReceiptStatus == "Delivered")
                .GroupBy(o => o.OrderDate.Value.Year)
                .Select(g => new
                {
                    Year = g.Key,
                    Revenue = g.Sum(x => (double?)x.Price) ?? 0
                })
                .OrderBy(g => g.Year)
                .ToList();

            ViewBag.RevenueYearLabels = string.Join(",", revenueByYear.Select(r => $"'Year {r.Year}'"));
            ViewBag.RevenueYearData = string.Join(",", revenueByYear.Select(r => r.Revenue));

            // 🥧 Tỷ lệ Status đơn hàng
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

            // 📚 Top 10 Book bán chạy (Pie chart)
            ViewBag.TopBooksLabels = string.Join(",", model.PopularBooks.Select(b => $"'{b.BookTitle}'"));
            ViewBag.TopBooksData = string.Join(",", model.PopularBooks.Select(b => b.Quantity));


            // 🧍‍♂️ Statistics: Number of newly registered customers per month in the current year
            int currentYear = DateTime.Now.Year;

            // Get all customers who registered in the current year (must have RegisterDate)
            var newUsers = db.CustomerAccounts
                .Where(c => c.RegisterDate.HasValue && c.RegisterDate.Value.Year == currentYear)
                .GroupBy(c => c.RegisterDate.Value.Month)
                .Select(g => new
                {
                    Month = g.Key,
                    Count = g.Count()
                })
                .OrderBy(g => g.Month)
                .ToList();

            // If some months have no new customers, still render them as 0
            var allMonths = Enumerable.Range(1, 12).ToList();
            var monthLabels = new List<string>();
            var monthCounts = new List<int>();

            foreach (var month in allMonths)
            {
                var found = newUsers.FirstOrDefault(x => x.Month == month);
                monthLabels.Add($"'Month {month}'");
                monthCounts.Add(found?.Count ?? 0);
            }

            // Send data to the View
            ViewBag.NewCustomerLabels = string.Join(",", monthLabels);
            ViewBag.NewCustomerData = string.Join(",", monthCounts);

            return View(model);
        }

        // ✅ Manage Orders
        public ActionResult Admin_ManageReceiptOrders()
        {
            if (Session["Admin"] == null)
            {
                return RedirectToAction("Guest_Login", "Guest_HomePage");
            }

            var orders = db.OrderReceipts.Select(o => new Admin_OrderProcessingViewModel
            {
                OrderReceiptID = o.OrderReceiptID,
                CustomerID = o.CustomerID,
                OrderDate = o.OrderDate,
                PaymentMethod = o.PaymentMethod,
                PaymentStatus = o.PaymentStatus,
                OrderReceiptStatus = o.OrderReceiptStatus,
                Price = o.Price,
            }).ToList();

            return View(orders);
        }

        public ActionResult Admin_ManageReceiptOrderDetails(string id)
        {
            if (Session["Admin"] == null)
            {
                return RedirectToAction("Guest_Login", "Guest_HomePage");
            }

            if (id == null) return HttpNotFound();

            var order = db.OrderReceipts.FirstOrDefault(o => o.OrderReceiptID == id);
            var details = db.OrderReceiptDetails.Where(d => d.OrderReceiptID == id).ToList();

            if (order == null) return HttpNotFound();

            var viewModel = new OrderDetailsViewModel
            {
                Order = order,
                Details = details
            };

            return View(viewModel);
        }

        [HttpPost]
        public ActionResult Admin_UpdatePaymentStatus(string id, string newStatus)
        {
            if (Session["Admin"] == null)
            {
                return RedirectToAction("Guest_Login", "Guest_HomePage");
            }

            try
            {
                var order = db.OrderReceipts.FirstOrDefault(o => o.OrderReceiptID == id);
                if (order == null)
                    return HttpNotFound();

                order.PaymentStatus = newStatus;

                var details = db.OrderReceiptDetails.Where(d => d.OrderReceiptID == id).ToList();
                foreach (var detail in details)
                {
                    detail.PaymentStatus = newStatus;
                }

                db.SaveChanges();
                TempData["SuccessMessage"] = "Payment status updated successfully!";
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = "Error: " + ex.Message;
            }

            return RedirectToAction("Admin_ManageReceiptOrders");
        }

        [HttpPost]
        public ActionResult Admin_UpdateOrderStatus(string id, string newStatus)
        {
            if (Session["Admin"] == null)
            {
                return RedirectToAction("Guest_Login", "Guest_HomePage");
            }

            try
            {
                var order = db.OrderReceipts.FirstOrDefault(o => o.OrderReceiptID == id);
                if (order == null)
                    return HttpNotFound();

                order.OrderReceiptStatus = newStatus;

                var details = db.OrderReceiptDetails.Where(d => d.OrderReceiptID == id).ToList();
                foreach (var detail in details)
                {
                    detail.OrderReceiptStatus = newStatus;
                }

                db.SaveChanges();
                TempData["SuccessMessage"] = "Order status updated successfully!";
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = "Error: " + ex.Message;
            }

            return RedirectToAction("Admin_ManageReceiptOrders");
        }

        [HttpPost]
        public ActionResult RefundOrder(string id)
        {
            if (Session["Admin"] == null)
            {
                return RedirectToAction("Guest_Login", "Guest_HomePage");
            }

            var orderDetail = db.OrderReceiptDetails.FirstOrDefault(x => x.OrderReceiptDetailsID == id);
            if (orderDetail != null)
            {
                orderDetail.OrderReceiptStatus = "Refunded";

                // ✅ Update bảng OrderReceipt đồng bộ
                var orderReceipt = db.OrderReceipts.FirstOrDefault(x => x.OrderReceiptID == orderDetail.OrderReceiptID);
                if (orderReceipt != null)
                {
                    orderReceipt.OrderReceiptStatus = "Refunded";
                }

                db.SaveChanges();
            }
            return RedirectToAction("Admin_ManageReceiptOrders");
        }

        // ===============================
        // BANNER MANAGEMENT
        // ===============================
        public ActionResult Admin_ManageBanners()
        {
            var banners = db.Banners.ToList();
            return View("Admin_ManageBanners", banners); // View: Admin_ManageBanners.cshtml
        }

        // ✅ GET: Create Banner
        public ActionResult Admin_ManageBanners_CreateBanner()
        {
            // Truyền model rỗng để tránh NullReferenceException trong View
            return View("Admin_ManageBanners_CreateBanner", new Banner());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Admin_ManageBanners_CreateBanner(Banner model)
        {
            if (ModelState.IsValid)
            {
                // Nếu IsActive = null thì gán mặc định = false (Inactive)
                model.IsActive = model.IsActive ?? false;

                db.Banners.Add(model);
                db.SaveChanges();

                return RedirectToAction("Admin_ManageBanners");
            }

            // Trả lại view kèm model để hiển thị lỗi nhập liệu (nếu có)
            return View("Admin_ManageBanners_CreateBanner", model);
        }

        public ActionResult Admin_ManageBanners_EditBanner(int id)
        {
            var banner = db.Banners.Find(id);
            if (banner == null)
                return HttpNotFound();

            return View("Admin_ManageBanners_EditBanner", banner);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Admin_ManageBanners_EditBanner(Banner model)
        {
            if (ModelState.IsValid)
            {
                model.IsActive = model.IsActive ?? false;

                db.Entry(model).State = System.Data.Entity.EntityState.Modified;
                db.SaveChanges();

                return RedirectToAction("Admin_ManageBanners");
            }

            return View("Admin_ManageBanners_EditBanner", model);
        }

        public ActionResult Admin_DeleteBanner(int id)
        {
            var banner = db.Banners.Find(id);
            if (banner != null)
            {
                db.Banners.Remove(banner);
                db.SaveChanges();
            }

            return RedirectToAction("Admin_ManageBanners");
        }

        // ===============================
        // PROMOTIONAL CONTENT MANAGEMENT
        // ===============================
        public ActionResult Admin_ManagePromotions()
        {
            var promos = db.PromotionalContents.ToList();
            return View("Admin_ManagePromotions", promos); // View: Admin_ManagePromotions.cshtml
        }

        public ActionResult Admin_ManagePromotions_CreatePromotion() => View("Admin_ManagePromotions_CreatePromotion");

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Admin_ManagePromotions_CreatePromotion(PromotionalContent model)
        {
            if (ModelState.IsValid)
            {
                // Nếu IsActive = null thì gán false (Inactive)
                model.IsActive = model.IsActive ?? false;

                // ✅ Gán LinkUrl (nếu rỗng thì để null)
                model.LinkUrl = string.IsNullOrWhiteSpace(model.LinkUrl) ? null : model.LinkUrl.Trim();

                db.PromotionalContents.Add(model);
                db.SaveChanges();

                return RedirectToAction("Admin_ManagePromotions");
            }

            return View("Admin_ManagePromotions_CreatePromotion", model);
        }

        public ActionResult Admin_ManagePromotions_EditPromotion(int id)
        {
            var promo = db.PromotionalContents.Find(id);
            if (promo == null) return HttpNotFound();
            return View("Admin_ManagePromotions_EditPromotion", promo);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Admin_ManagePromotions_EditPromotion(PromotionalContent model)
        {
            if (ModelState.IsValid)
            {
                model.IsActive = model.IsActive ?? false;

                // ✅ Gán LinkUrl (nếu rỗng thì để null)
                model.LinkUrl = string.IsNullOrWhiteSpace(model.LinkUrl) ? null : model.LinkUrl.Trim();

                db.Entry(model).State = System.Data.Entity.EntityState.Modified;
                db.SaveChanges();

                return RedirectToAction("Admin_ManagePromotions");
            }

            return View("Admin_ManagePromotions_EditPromotion", model);
        }

        public ActionResult Admin_DeletePromotion(int id)
        {
            var promo = db.PromotionalContents.Find(id);
            if (promo != null)
            {
                db.PromotionalContents.Remove(promo);
                db.SaveChanges();
            }
            return RedirectToAction("Admin_ManagePromotions");
        }

        // ✅ Customer Management
        public ActionResult Admin_ManageCustomerAccount()
        {
            if (Session["Admin"] == null)
            {
                return RedirectToAction("Guest_Login", "Guest_HomePage");
            }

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
            if (Session["Admin"] == null)
            {
                return RedirectToAction("Guest_Login", "Guest_HomePage");
            }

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
            if (Session["Admin"] == null)
            {
                return RedirectToAction("Guest_Login", "Guest_HomePage");
            }

            if (string.IsNullOrEmpty(id)) return RedirectToAction("Admin_ManageCustomerAccount");

            var acc = db.CustomerAccounts.FirstOrDefault(c => c.CustomerID == id);
            if (acc != null)
            {
                acc.AccountStatus = newStatus;
                db.SaveChanges();
            }
            return RedirectToAction("Admin_ManageCustomerAccount");
        }

        public ActionResult Admin_Logout()
        {
            // Delete session login
            Session.Clear();
            Session.Abandon();

            // Trả về Guest_Home
            return RedirectToAction("Guest_Home", "Guest_HomePage");
        }
        // ==========================
        // INVENTORY MANAGEMENT (BOOK CRUD + IMPORT CSV)
        // ==========================

        // 📌 Danh Book tất cả Book
        public ActionResult Admin_ManageInventory()
        {
            if (Session["Admin"] == null)
            {
                return RedirectToAction("Guest_Login", "Guest_HomePage");
            }
            var books = db.Books.ToList();
            return View("Admin_ManageInventory", books); // View: Admin_ManageInventory.cshtml
        }

        // 📌 More details Book
        public ActionResult Admin_ManageInventory_BookDetails(string id)
        {
            var loginCheck = RedirectIfNotLoggedIn();
            if (loginCheck != null) return loginCheck;

            var account = GetLoggedInCustomer();
            if (account == null)
                return RedirectToAction("Guest_Login", "Guest_HomePage");

            if (string.IsNullOrEmpty(id)) return HttpNotFound();

            var book = db.Books.Include("BookCategory").FirstOrDefault(b => b.ISBN == id);
            if (book == null) return HttpNotFound();

            var bookImages = db.BookImages
                   .Where(i => i.ISBN == id)
                   .OrderBy(i => i.PageNumber)
                   .Select(i => i.BookImageID)
                   .ToList();

            ViewBag.BookImages = bookImages;

            return View("Admin_ManageInventory_BookDetails", book); // View: Admin_ManageInventory_BookDetails.cshtml
        }
        // =========================
        // GET: Lấy danh sách đánh giá của sách
        // =========================
        public JsonResult GetBookRatings(string isbn)
        {
            using (var db = new BookStoreEntities())
            {
                var ratings = db.BookRatings
                    .Where(r => r.ISBN == isbn)
               .OrderByDescending(r => r.RatingDate)
             .Select(r => new
             {
                 r.CustomerName,
                 r.RatingValue,
                 r.Comment,
                 RatingDate = r.RatingDate.HasValue
                     ? (SqlFunctions.DatePart("day", r.RatingDate).ToString() + "/" +
                        SqlFunctions.DatePart("month", r.RatingDate).ToString() + "/" +
                        SqlFunctions.DatePart("year", r.RatingDate).ToString())
                     : ""
             }).ToList();

                return Json(ratings, JsonRequestBehavior.AllowGet);
            }
        }
        // 📌 Add book (GET)
        public ActionResult Admin_ManageInventory_CreateBook()
        {
            if (Session["Admin"] == null)
            {
                return RedirectToAction("Guest_Login", "Guest_HomePage");
            }
            ViewBag.CategoryID = new SelectList(db.BookCategories, "CategoryID", "CategoryName");
            return View("Admin_ManageInventory_CreateBook"); // View: Admin_ManageInventory_CreateBook.cshtml
        }

        // 📌 Add book (POST)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Admin_ManageInventory_CreateBook(Book model, HttpPostedFileBase CoverImageFile, IEnumerable<HttpPostedFileBase> BookImageFiles)
        {
            if (Session["Admin"] == null)
                return RedirectToAction("Guest_Login", "Guest_HomePage");

            if (ModelState.IsValid)
            {
                // ✅ Xử lý trạng thái mặc định
                if (model.Quantity == 0)
                    model.BookStatus = "Unavailable";
                else if (string.IsNullOrEmpty(model.BookStatus))
                    model.BookStatus = "Available";

                // ✅ Thư mục lưu ảnh
                string uploadFolder = Server.MapPath("~/img/anhsach/");
                if (!Directory.Exists(uploadFolder))
                    Directory.CreateDirectory(uploadFolder);

                // ✅ Lưu ảnh bìa
                if (CoverImageFile != null && CoverImageFile.ContentLength > 0)
                {
                    string coverFileName = Path.GetFileName(CoverImageFile.FileName);
                    string coverPath = Path.Combine(uploadFolder, coverFileName);
                    CoverImageFile.SaveAs(coverPath);
                    model.CoverImage = coverFileName;
                }
                else
                {
                    model.CoverImage = "No Image.jpg";
                }

                // ✅ Lưu sách
                db.Books.Add(model);
                db.SaveChanges();

                // ✅ Lưu các trang sách (BookImage)
                if (BookImageFiles != null)
                {
                    int pageNumber = 1;
                    foreach (var file in BookImageFiles)
                    {
                        if (file != null && file.ContentLength > 0)
                        {
                            string fileName = Path.GetFileName(file.FileName);
                            string filePath = Path.Combine(uploadFolder, fileName);
                            file.SaveAs(filePath);

                            var image = new BookImage
                            {
                                BookImageID = fileName,
                                ISBN = model.ISBN,
                                PageNumber = pageNumber++
                            };
                            db.BookImages.Add(image);
                        }
                    }
                    db.SaveChanges();
                }

                TempData["SuccessMessage"] = "Book added successfully!";
                return RedirectToAction("Admin_ManageInventory");
            }

            ViewBag.CategoryID = new SelectList(db.BookCategories, "CategoryID", "CategoryName", model.CategoryID);
            return View("Admin_ManageInventory_CreateBook", model);
        }


        // 📌 Edit Book (GET)
        public ActionResult Admin_ManageInventory_EditBook(string id)
        {
            if (Session["Admin"] == null)
                return RedirectToAction("Guest_Login", "Guest_HomePage");

            if (string.IsNullOrEmpty(id))
                return HttpNotFound();

            var book = db.Books.Find(id);
            if (book == null)
                return HttpNotFound();

            // Lấy danh sách ảnh trang sách
            var bookImages = db.BookImages
                .Where(i => i.ISBN == id)
                .OrderBy(i => i.PageNumber)
                .Select(i => i.BookImageID)
                .ToList();

            ViewBag.BookImages = bookImages;

            ViewBag.CategoryID = new SelectList(db.BookCategories, "CategoryID", "CategoryName", book.CategoryID);
            return View("Admin_ManageInventory_EditBook", book);
        }

        // 📌 Edit Book (POST)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Admin_ManageInventory_EditBook(Book model, HttpPostedFileBase CoverImageFile, IEnumerable<HttpPostedFileBase> BookImageFiles)
        {
            if (Session["Admin"] == null)
                return RedirectToAction("Guest_Login", "Guest_HomePage");

            if (ModelState.IsValid)
            {
                var book = db.Books.Find(model.ISBN);
                if (book == null)
                    return HttpNotFound();

                // ✅ Cập nhật thông tin cơ bản
                book.BookTitle = model.BookTitle;
                book.BookDescription = model.BookDescription;
                book.AuthorName = model.AuthorName;
                book.PublisherName = model.PublisherName;
                book.Year = model.Year;
                book.Quantity = model.Quantity;
                book.BookPrice = model.BookPrice;
                book.CategoryID = model.CategoryID;

                // ✅ Ảnh bìa
                if (CoverImageFile != null && CoverImageFile.ContentLength > 0)
                {
                    string fileName = Path.GetFileName(CoverImageFile.FileName);
                    string savePath = Server.MapPath("~/img/anhsach/" + fileName);
                    CoverImageFile.SaveAs(savePath);
                    book.CoverImage = fileName;
                }

                // ✅ Ảnh trang sách
                if (BookImageFiles != null && BookImageFiles.Any(f => f != null && f.ContentLength > 0))
                {
                    int currentMaxPage = db.BookImages.Where(i => i.ISBN == model.ISBN).Select(i => (int?)i.PageNumber).Max() ?? 0;

                    foreach (var file in BookImageFiles)
                    {
                        if (file != null && file.ContentLength > 0)
                        {
                            string fileName = Path.GetFileName(file.FileName);
                            string savePath = Server.MapPath("~/img/anhsach/" + fileName);
                            file.SaveAs(savePath);

                            db.BookImages.Add(new BookImage
                            {
                                BookImageID = fileName,
                                ISBN = model.ISBN,
                                PageNumber = ++currentMaxPage
                            });
                        }
                    }
                }

                db.SaveChanges();
                TempData["Success"] = "✅ Book updated successfully!";
                return RedirectToAction("Admin_ManageInventory");
            }

            ViewBag.CategoryID = new SelectList(db.BookCategories, "CategoryID", "CategoryName", model.CategoryID);
            return View(model);
        }


        // 📌 Delete Book (GET)
        public ActionResult Admin_ManageInventory_DeleteBook(string id)
        {
            if (Session["Admin"] == null)
            {
                return RedirectToAction("Guest_Login", "Guest_HomePage");
            }
            if (string.IsNullOrEmpty(id)) return HttpNotFound();
            var book = db.Books.Find(id);
            if (book == null) return HttpNotFound();
            return View("Admin_ManageInventory_DeleteBook", book); // View: Admin_ManageInventory_DeleteBook.cshtml
        }

        // 📌 Delete Book (POST)
        [HttpPost, ActionName("Admin_ManageInventory_DeleteBook")]
        [ValidateAntiForgeryToken]
        public ActionResult Admin_ManageInventory_DeleteBookConfirmed(string id)
        {
            if (Session["Admin"] == null)
            {
                return RedirectToAction("Guest_Login", "Guest_HomePage");
            }
            var book = db.Books.Find(id);
            if (book != null)
            {
                db.Books.Remove(book);
                db.SaveChanges();
            }
            return RedirectToAction("Admin_ManageInventory");
        }

        // 📌 Import CSV (ISBN, Title, Author, Publisher, Year, Quantity, Price, CategoryID, CoverImage)
        [HttpPost]
        public ActionResult Admin_ImportBooks(HttpPostedFileBase file)
        {
            if (Session["Admin"] == null)
            {
                return RedirectToAction("Guest_Login", "Guest_HomePage");
            }
            if (file != null && file.ContentLength > 0)
            {
                using (var reader = new StreamReader(file.InputStream))
                {
                    string line;
                    while ((line = reader.ReadLine()) != null)
                    {
                        var values = line.Split(',');
                        if (values.Length >= 10)
                        {
                            var book = new Book
                            {
                                ISBN = values[0],
                                BookTitle = values[1],
                                BookDescription = values[2],
                                AuthorName = values[3],
                                PublisherName = values[4],
                                Year = int.TryParse(values[5], out var y) ? y : (int?)null,
                                Quantity = int.TryParse(values[6], out var q) ? q : (int?)null,
                                BookPrice = double.TryParse(values[7], out var p) ? p : (double?)null,
                                BookRate = int.TryParse(values[8], out var r) ? r : (int?)null,
                                CategoryID = values[9],
                                CoverImage = values.Length > 10 ? values[10] : null,
                                BookStatus = "Available" // mặc định
                            };

                            // tránh thêm trùng ISBN
                            if (!db.Books.Any(b => b.ISBN == book.ISBN))
                            {
                                db.Books.Add(book);
                            }
                        }
                    }
                }
                db.SaveChanges();
            }
            return RedirectToAction("Admin_ManageInventory");
        }

        //
        // GET: /Admin_Refund/Admin_Refund
        //
        public ActionResult Admin_Refund()
        {
            // 🔑 KIỂM TRA SESSION ĐẦU TIÊN
            if (Session["Admin"] == null)
            {
                return RedirectToAction("Guest_Login", "Guest_HomePage");
            }

            // 1. Lọc đơn hàng theo yêu cầu: Visa + Paid + (Cancel(Pending) HOẶC Refund(Pending))
            var orders = db.OrderReceipts
                .Include(o => o.OrderReceiptDetails)
                .Where(o =>
                    o.PaymentMethod == "Visa" &&
                    o.PaymentStatus == "Paid" &&
                    (o.OrderReceiptStatus == "Cancel (Pending)" ||
                     o.OrderReceiptStatus == "Refund (Pending)")
                )
                .ToList();

            // 2. Chuyển đổi sang ViewModel
            var viewModel = orders.Select(o => new RefundOrderViewModel
            {
                OrderReceiptID = o.OrderReceiptID,
                OrderDate = o.OrderDate ?? DateTime.Now,
                OrderReceiptStatus = o.OrderReceiptStatus,
                TotalAmount = o.OrderReceiptDetails.Sum(d => (d.Price ?? 0) * (d.Quantity ?? 0)),

                // Thông tin ngân hàng
                BankName = o.BankName,
                AccountNumber = o.AccountNumber,
                BeneficiaryName = o.BeneficiaryName,

                // Logic kiểm tra đã có STK chưa
                HasBankInfo = !string.IsNullOrEmpty(o.AccountNumber) && !string.IsNullOrEmpty(o.BeneficiaryName)
            }).ToList();

            // 3. Trả về View trong thư mục Views/Admin_HomePage/Admin_Refund.cshtml
            return View("~/Views/Admin_HomePage/Admin_Refund.cshtml", viewModel);
        }

        //
        // POST: /Admin_Refund/ConfirmRefunded
        //
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult ConfirmRefunded(string OrderReceiptID, HttpPostedFileBase ReceiptImage)
        {
            if (Session["Admin"] == null)
            {
                return RedirectToAction("Guest_Login", "Guest_HomePage");
            }

            var order = db.OrderReceipts
                .SingleOrDefault(o => o.OrderReceiptID == OrderReceiptID);

            if (order == null)
            {
                TempData["ErrorMessage"] = "Không tìm thấy đơn hàng.";
                return RedirectToAction("Admin_Refund");
            }

            // Xử lý Upload Ảnh (Không Lưu File)
            if (ReceiptImage != null && ReceiptImage.ContentLength > 0)
            {
                // ...
            }

            try
            {
                order.OrderReceiptStatus = "Refunded";
                db.SaveChanges();

                TempData["SuccessMessage"] = $"Đã xác nhận hoàn tiền thành công cho đơn hàng {OrderReceiptID}. Trạng thái đã chuyển thành **Refunded**.";
                return RedirectToAction("Admin_Refund");
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = "Lỗi khi cập nhật trạng thái hoàn tiền. " + ex.Message;
                return RedirectToAction("Admin_Refund");
            }
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                db.Dispose();
            }
            base.Dispose(disposing);
        }
    }
}