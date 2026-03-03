using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Data.Entity.SqlServer;
using System.Linq;
using System.Net;
using System.Net.Mail;
using System.Security.Cryptography;
using System.Text;
using System.Web;
using System.Web.Mvc;
using BookStore.HomeViewModels;
using BookStore.Models;
using BookStore.ViewModels;
using Microsoft.Owin.Security;
using Newtonsoft.Json;

namespace BookStore.Controllers
{
    public class Guest_HomePageController : Controller
    {
        [HttpGet]
        public ActionResult Contact()
        {
            return View();
        }

        // =====================================================
        #region 🏠 HOME, SEARCH & CATEGORY
        // =====================================================
        [HttpGet]
        public ActionResult Guest_Home()
        {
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
                Books = db.Books.Include("BookCategory").ToList(),
                BookCategories = db.BookCategories.Include(c => c.Books).ToList()
            };

            return View(model);
        }

        [HttpGet]
        public ActionResult Guest_Search(BookSearchViewModel model, string keyword)
        {
            var query = db.Books.Include("BookCategory").AsQueryable();

            if (!string.IsNullOrEmpty(keyword))
            {
                keyword = keyword.ToLower();
                query = query.Where(b =>
                    b.BookTitle.ToLower().Contains(keyword) ||
                    b.AuthorName.ToLower().Contains(keyword) ||
                    b.BookCategory.CategoryName.ToLower().Contains(keyword));
            }

            if (!string.IsNullOrEmpty(model.Title))
                query = query.Where(b => b.BookTitle.ToLower().Contains(model.Title.ToLower()));

            if (!string.IsNullOrEmpty(model.Author))
                query = query.Where(b => b.AuthorName.ToLower().Contains(model.Author.ToLower()));

            if (!string.IsNullOrEmpty(model.Category))
                query = query.Where(b => b.BookCategory.CategoryName.ToLower() == model.Category.ToLower());

            if (model.PriceMin.HasValue)
                query = query.Where(b => b.BookPrice >= (double)model.PriceMin.Value);

            if (model.PriceMax.HasValue)
                query = query.Where(b => b.BookPrice <= (double)model.PriceMax.Value);

            if (model.Year.HasValue)
                query = query.Where(b => b.Year == model.Year.Value);

            model.Results = query.ToList();
            model.BookCategories = db.BookCategories.ToList();

            return View("Guest_Search", model);
        }

        [HttpGet]
        public ActionResult Guest_Category(string id)
        {
            var category = db.BookCategories.FirstOrDefault(c => c.CategoryID == id);
            if (category == null) return HttpNotFound();

            var model = new HomeViewModel
            {
                Books = db.Books.Where(b => b.CategoryID == id).ToList(),
                BookCategories = db.BookCategories.ToList()
            };

            ViewBag.CategoryName = category.CategoryName;
            return View(model);
        }

        [HttpGet]
        public ActionResult Guest_BookDetails(string id)
        {
            if (string.IsNullOrEmpty(id))
                return HttpNotFound();

            // Lấy thông tin sách và category
            var book = db.Books.Include("BookCategory").FirstOrDefault(b => b.ISBN == id);

            if (book == null) return HttpNotFound();

            // ✅ Lưu sách đã xem gần đây vào cookie
            var viewedCookie = Request.Cookies["RecentlyViewed"];
            List<RecentViewItem> viewedList = new List<RecentViewItem>();

            if (viewedCookie != null)
            {
                try
                {
                    var decoded = HttpUtility.UrlDecode(viewedCookie.Value);
                    viewedList = JsonConvert.DeserializeObject<List<RecentViewItem>>(decoded) ?? new List<RecentViewItem>();
                }
                catch { viewedList = new List<RecentViewItem>(); }
            }

            // Nếu sách đã có thì xóa cũ để thêm mới (tránh trùng)
            viewedList.RemoveAll(v => v.BookId == id);

            // Thêm sách mới
            viewedList.Insert(0, new RecentViewItem
            {
                BookId = id,
                ViewedAt = DateTime.Now
            });

            // Giữ tối đa 10 sách gần nhất
            if (viewedList.Count > 10)
                viewedList = viewedList.Take(10).ToList();

            // Lưu lại cookie
            var json = JsonConvert.SerializeObject(viewedList);
            var cookie = new HttpCookie("RecentlyViewed", HttpUtility.UrlEncode(json))
            {
                Expires = DateTime.Now.AddDays(30)
            };
            Response.Cookies.Add(cookie);

            // ✅ Đọc lại cookie để hiển thị ở ViewBag
            List<Book> recentBooks = new List<Book>();
            try
            {
                var isbns = viewedList.Select(v => v.BookId).ToList();
                recentBooks = db.Books
                                .Where(b => isbns.Contains(b.ISBN))
                                .ToList();
            }
            catch { }

            // Lấy danh sách các ảnh trong BookImage liên quan đến ISBN
            var bookImages = db.BookImages
                   .Where(i => i.ISBN == id)
                   .OrderBy(i => i.PageNumber)
                   .Select(i => i.BookImageID)
                   .ToList();

            ViewBag.RecentViewed = viewedList;
            ViewBag.RecentBooks = recentBooks;
            ViewBag.BookImages = bookImages;

            return View(book);
        }

        // =====================================================
        #region 🛒 CART MANAGEMENT
        // =====================================================
        public ActionResult Guest_ShoppingCart()
        {
            var cart = Session["BookCart"] as List<CartItem> ?? new List<CartItem>();
            ViewBag.CartCount = cart.Sum(c => c.Quantity);
            if (Session["CustomerID"] == null)
            {
                ViewBag.RequireLogin = true;
                return View();
            }
            return View("Guest_ShoppingCart");
        }

        [HttpPost]
        public JsonResult Guest_AddToCart(string id, int quantity = 1)
        {
            var book = db.Books.FirstOrDefault(b => b.ISBN == id);
            if (book == null)
                return Json(new { success = false });

            var cart = Session["BookCart"] as List<CartItem> ?? new List<CartItem>();
            var existing = cart.FirstOrDefault(c => c.Book.ISBN == id);

            if (existing != null)
                existing.Quantity += quantity;
            else
                cart.Add(new CartItem { Book = book, Quantity = quantity });

            Session["BookCart"] = cart;
            return Json(new { success = true, count = cart.Sum(c => c.Quantity) });
        }

        public ActionResult Guest_RemoveFromCart(string id)
        {
            var cart = Session["BookCart"] as List<CartItem>;
            if (cart != null)
            {
                var item = cart.FirstOrDefault(b => b.Book.ISBN == id);
                if (item != null)
                    cart.Remove(item);

                Session["BookCart"] = cart;
            }
            return RedirectToAction("Guest_ShoppingCart");
        }
        #endregion

        // =====================================================
        #region 💖 WISHLIST
        // =====================================================
        //phan Wishlist
        private List<string> GetWishlistFromCookie()
        {
            var cookie = Request.Cookies["wishlist"];
            if (cookie != null)
            {
                try
                {
                    // 🔥 Giải mã URL trước khi deserialize
                    var decoded = HttpUtility.UrlDecode(cookie.Value);
                    return JsonConvert.DeserializeObject<List<string>>(decoded) ?? new List<string>();
                }
                catch
                {
                    return new List<string>();
                }
            }
            return new List<string>();
        }


        private void SaveWishlistToCookie(List<string> wishlist)
        {
            var json = JsonConvert.SerializeObject(wishlist);
            var cookie = new HttpCookie("wishlist", HttpUtility.UrlEncode(json))
            {
                Expires = DateTime.Now.AddDays(30)
            };
            Response.Cookies.Add(cookie);
        }


        public ActionResult Wishlist()
        {
            var wishlistIds = GetWishlistFromCookie();
            var wishlist = db.Books
                             .Where(b => wishlistIds.Contains(b.ISBN))
                             .Select(b => new WishlistItem { Book = b })
                             .ToList();

            return View(wishlist);
        }

        [HttpPost]
        public JsonResult AddToWishlist(string id)
        {
            if (string.IsNullOrEmpty(id))
                return Json(new { success = false });

            var book = db.Books.FirstOrDefault(b => b.ISBN == id);
            if (book == null)
                return Json(new { success = false });

            var wishlist = GetWishlistFromCookie();

            if (!wishlist.Contains(id))
            {
                wishlist.Add(id);
                SaveWishlistToCookie(wishlist);
            }

            return Json(new { success = true, count = wishlist.Count });
        }


        public ActionResult RemoveFromWishlist(string id)
        {
            var wishlist = GetWishlistFromCookie();
            if (wishlist != null && wishlist.Contains(id))
            {
                wishlist.Remove(id);
                SaveWishlistToCookie(wishlist);
            }
            return RedirectToAction("Wishlist");
        }


        public ActionResult MoveToCart(string id)
        {
            // ====== 1️⃣ Lấy wishlist từ cookie ======
            var wishlistCookie = Request.Cookies["wishlist"];
            List<string> wishlist = new List<string>();

            if (wishlistCookie != null)
            {
                try
                {
                    var decoded = HttpUtility.UrlDecode(wishlistCookie.Value);
                    wishlist = JsonConvert.DeserializeObject<List<string>>(decoded) ?? new List<string>();
                }
                catch
                {
                    wishlist = new List<string>();
                }
            }

            // ====== 2️⃣ Lấy giỏ hàng từ Session ======
            List<CartItem> cart = Session["BookCart"] as List<CartItem> ?? new List<CartItem>();

            // ====== 3️⃣ Lấy thông tin sách từ database ======
            var book = db.Books.FirstOrDefault(b => b.ISBN == id);
            if (book == null)
                return RedirectToAction("Wishlist"); // book not found

            // ====== 4️⃣ Thêm sách sang giỏ hàng ======
            var existing = cart.FirstOrDefault(c => c.Book.ISBN == id);
            if (existing != null)
                existing.Quantity += 1;
            else
                cart.Add(new CartItem { Book = book, Quantity = 1 });

            // ====== 6️⃣ Lưu wishlist vào cookie ======
            var wishlistJson = JsonConvert.SerializeObject(wishlist);
            var newWishlistCookie = new HttpCookie("wishlist", HttpUtility.UrlEncode(wishlistJson))
            {
                Expires = DateTime.Now.AddDays(30)
            };
            Response.Cookies.Add(newWishlistCookie);

            // ====== 7️⃣ Lưu giỏ hàng vào Session ======
            Session["BookCart"] = cart;

            // ====== 8️⃣ Chuyển hướng sang giỏ hàng ======
            return RedirectToAction("Guest_ShoppingCart");
        }

        #endregion

        //Book Rating      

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
        public JsonResult GetTopRatedBooks()
        {
            using (var db = new BookStoreEntities())
            {
                // Gom nhóm theo ISBN để tính trung bình điểm (thang 5)
                var query = (from r in db.BookRatings
                             join b in db.Books on r.ISBN equals b.ISBN
                             group r by new
                             {
                                 b.ISBN,
                                 b.BookTitle,
                                 b.AuthorName,
                                 b.CoverImage,
                                 b.BookPrice
                             } into g
                             select new
                             {
                                 g.Key.ISBN,
                                 g.Key.BookTitle,
                                 g.Key.AuthorName,
                                 g.Key.CoverImage,
                                 g.Key.BookPrice,
                                 AvgRatingRaw = g.Average(x => (double?)x.RatingValue),
                                 RatingCount = g.Count()
                             })
                             .OrderByDescending(x => x.AvgRatingRaw)
                             .Take(10)
                             .ToList();

                // Làm tròn và format dữ liệu sau khi lấy về
                var topBooks = query.Select(x => new
                {
                    x.ISBN,
                    x.BookTitle,
                    x.AuthorName,
                    x.CoverImage,
                    x.BookPrice,
                    AvgRating = Math.Round(x.AvgRatingRaw ?? 0.0, 1),
                    x.RatingCount
                }).ToList();

                return Json(topBooks, JsonRequestBehavior.AllowGet);
            }
        }

        #endregion
        public ActionResult Guest_About()
        {
            return View();
        }


        // GET: Register
        [HttpGet]
        public ActionResult Guest_Register()
        {
            return View();
        }

        private string GenerateCustomerId(BookStoreEntities db)
        {
            var last = db.CustomerAccounts
                         .OrderByDescending(c => c.CustomerID)
                         .FirstOrDefault();
            if (last == null) return "C250000";

            int number = int.Parse(last.CustomerID.Substring(1));
            return "C" + (number + 1).ToString("D6"); // C250025 -> C250026
        }


        [HttpPost]
        public ActionResult Guest_Register(Guest_RegisterViewModel model)
        {
            if (!ModelState.IsValid) return View(model);

            using (var db = new BookStoreEntities())
            {
                // 🔹 1. Kiểm tra email đã tồn tại chưa
                var exist = db.CustomerAccounts
                              .FirstOrDefault(c => c.CustomerEmail == model.CustomerEmail);
                if (exist != null)
                {
                    ViewBag.Error = "Email already exists";
                    return View(model);
                }

                // 🔹 2. Tạo CustomerID mới
                string newId = GenerateCustomerId(db);

                // 🔹 3. Tạo Customer
                var customer = new Customer
                {
                    CustomerEmail = model.CustomerEmail,
                    CustomerName = model.CustomerName,
                    CustomerAddress = model.CustomerAddress,
                    CustomerPhoneNumber = model.CustomerPhoneNumber
                };

                // 🔹 4. Mã hóa mật khẩu
                string hashedPassword = GetMD5(model.Password);

                // 🔹 5. Tạo CustomerAccount
                var account = new CustomerAccount
                {
                    CustomerID = newId,
                    CustomerEmail = model.CustomerEmail,
                    CustomerPassword = hashedPassword, // ✅ Lưu mật khẩu đã mã hóa
                    Position = "Customer",
                    AccountStatus = "Valid",
                    RegisterDate = DateTime.Now,
                };

                // 🔹 6. Lưu cả 2 bảng
                db.Customers.Add(customer);
                db.CustomerAccounts.Add(account);
                db.SaveChanges();
            }

            TempData["RegisterSuccess"] = "Account created successfully!";
            return RedirectToAction("Guest_Register");
        }

        [HttpGet]
        public ActionResult Guest_Login()
        {
            return View("Guest_Login");
        }

        [HttpPost]
        public ActionResult Guest_Login(string email, string password)
        {
            using (var db = new BookStoreEntities())
            {
                string hashedPassword = GetMD5(password); // 🔥 Mã hóa giống ForgotPassword

                var userCus = db.CustomerAccounts.FirstOrDefault(c => c.CustomerEmail == email && c.CustomerPassword == hashedPassword);
                if (userCus != null)
                {
                    if (userCus.AccountStatus == "Valid")
                    {
                        Session["Customer"] = userCus;
                        return RedirectToAction("Customer_Home", "Customer_HomePage");
                    }
                    else if (userCus.AccountStatus == "Invalid")
                    {
                        ViewBag.Error = "Invalid account - Your account has been deactivated.";
                        return View();
                    }
                }

                var userAd = db.AdminAccounts.FirstOrDefault(a => a.AdminEmail == email && a.AdminPassword == hashedPassword);
                if (userAd != null)
                {
                    if (userAd.AccountStatus == "Valid")
                    {
                        Session["Admin"] = userAd;
                        return RedirectToAction("Admin_Home", "Admin_HomePage");
                    }
                    else if (userAd.AccountStatus == "Invalid")
                    {
                        ViewBag.Error = "Invalid account - Your account has been deactivated.";
                        return View();
                    }
                }

                ViewBag.Error = "Invalid email or password";
                return View();

            }
        }

        private BookStoreEntities db = new BookStoreEntities();
        // Bắt đầu đăng nhập với Google
        public void GoogleLogin()
        {
            HttpContext.GetOwinContext().Authentication.Challenge(
                new AuthenticationProperties { RedirectUri = Url.Action("GoogleLoginCallback", "Guest_HomePage") },
                "Google");
        }

        // Callback sau khi đăng nhập Google thành công
        public ActionResult GoogleLoginCallback()
        {
            var loginInfo = HttpContext.GetOwinContext().Authentication.GetExternalLoginInfo();
            if (loginInfo == null)
            {
                return RedirectToAction("Guest_Login");
            }

            string email = loginInfo.Email;
            string fullName = loginInfo.ExternalIdentity?.Name ?? "Google User";

            var customerAccount = db.CustomerAccounts.FirstOrDefault(c => c.CustomerEmail == email);
            var customer = db.Customers.FirstOrDefault(c => c.CustomerEmail == email);

            if (customerAccount == null)
            {
                // ✅ Tạo CustomerAccount
                string newId = GenerateCustomerId(db);

                customerAccount = new CustomerAccount
                {
                    CustomerID = newId,
                    CustomerEmail = email,
                    CustomerPassword = Guid.NewGuid().ToString(),
                    Position = "Customer",
                    AccountStatus = "Valid"
                };
                db.CustomerAccounts.Add(customerAccount);

                // ✅ Tạo Customer
                customer = new Customer
                {
                    CustomerEmail = email,
                    CustomerName = fullName,
                    CustomerAddress = "",
                    CustomerPhoneNumber = ""
                };
                db.Customers.Add(customer);

                db.SaveChanges();
            }

            // ✅ Lưu Session cho toàn hệ thống
            Session["Customer"] = customerAccount;
            Session["CustomerID"] = customerAccount.CustomerID;
            Session["CustomerEmail"] = customerAccount.CustomerEmail;
            Session["CustomerName"] = customer?.CustomerName ?? email;

            // ✅ Chuyển sang trang Customer_Home
            return RedirectToAction("Customer_Home", "Customer_HomePage");
        }

        // GET: Forgot Password
        [HttpGet]
        public ActionResult Guest_ForgotPassword()
        {
            return View();
        }

        // POST: Send Reset Email
        [HttpPost]
        public ActionResult Guest_ForgotPassword(string Email)
        {
            // Check if email exists in CustomerAccount
            var account = db.CustomerAccounts.FirstOrDefault(a => a.CustomerEmail == Email);

            if (account == null)
            {
                TempData["Error"] = "This email does not exist in our system!";
                return View();
            }

            // Generate a temporary password
            string tempPassword = Guid.NewGuid().ToString().Substring(0, 8);

            // Hash the password (MD5 or SHA256)
            string hashedPassword = GetMD5(tempPassword);

            // Update database
            account.CustomerPassword = hashedPassword;
            account.AccountStatus = "Valid"; // optional: ensure account is active
            account.ResetToken = null;
            account.TokenExpiry = null;

            db.SaveChanges();

            // Send email
            try
            {
                SendResetEmail(Email, tempPassword);
                TempData["Success"] = "A new temporary password has been sent to your email.";
            }
            catch (Exception ex)
            {
                TempData["Error"] = "Error sending email: " + ex.Message;
            }

            return View();
        }

        // Helper: Send Email
        private void SendResetEmail(string toEmail, string tempPassword)
        {
            string fromEmail = "tranvikiet0488@gmail.com"; // your sender email
            string fromPassword = "afghrivekxeunpjy"; // Gmail app password

            string subject = "F4 BookStore - Password Reset";
            string body = $@"
                <h3>Dear Customer,</h3>
                <p>We received a request to reset your password.</p>
                <p>Your new temporary password is: <b>{tempPassword}</b></p>
                <p>Please log in and change your password after logging in.</p>
                <br>
                <p>Best regards,<br>F4 BookStore Team</p>";

            MailMessage mail = new MailMessage();
            mail.From = new MailAddress(fromEmail, "F4 BookStore");
            mail.To.Add(toEmail);
            mail.Subject = subject;
            mail.Body = body;
            mail.IsBodyHtml = true;

            SmtpClient smtp = new SmtpClient("smtp.gmail.com")
            {
                Port = 587,
                Credentials = new NetworkCredential(fromEmail, fromPassword),
                EnableSsl = true
            };

            smtp.Send(mail);
        }

        // Hàm mã hóa MD5
        private string GetMD5(string input)
        {
            using (MD5 md5 = MD5.Create())
            {
                byte[] inputBytes = Encoding.UTF8.GetBytes(input);
                byte[] hashBytes = md5.ComputeHash(inputBytes);
                StringBuilder sb = new StringBuilder();
                for (int i = 0; i < hashBytes.Length; i++)
                {
                    sb.Append(hashBytes[i].ToString("x2"));
                }
                return sb.ToString();
            }
        }
        
    }
}