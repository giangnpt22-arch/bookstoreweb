using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Web.Mvc;
using BookStore.Models;
using BookStore.HomeViewModels;
using BookStore.ViewModels;
using System.Reflection;
using System.Configuration;
using System.Data.Entity.Infrastructure;
using System.Web;
using vnpay_cs;
using Rotativa.MVC;
using System.Text;
using Newtonsoft.Json;
using System.Data.Entity.SqlServer;

namespace BookStore.Controllers
{
    public class Customer_HomePageController : Controller
    {
        // 🔹 Use your main EF context
        private readonly BookStoreEntities db = new BookStoreEntities();

        // =====================================================
        #region 🟢 COMMON UTILITIES
        // =====================================================
        private CustomerAccount GetLoggedInCustomer()
        {
            return Session["Customer"] as CustomerAccount;
        }

        private ActionResult RedirectIfNotLoggedIn()
        {
            if (Session["Customer"] == null)
            {
                return RedirectToAction("Guest_Login", "Guest_HomePage");
            }
            return null;
        }
        #endregion

        // =====================================================
        #region 🏠 HOME, SEARCH & CATEGORY
        // =====================================================
        [HttpGet]
        public ActionResult Customer_Home()
        {
            var loginCheck = RedirectIfNotLoggedIn();
            if (loginCheck != null) return loginCheck;

            var account = GetLoggedInCustomer();
            var customer = db.Customers.FirstOrDefault(c => c.CustomerEmail == account.CustomerEmail);
            ViewBag.CustomerName = customer?.CustomerName ?? account.CustomerEmail;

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

            // ✅ Lấy danh sách sách đã xem gần đây từ cookie
            var viewedCookie = Request.Cookies["RecentlyViewed"];
            List<RecentViewItem> viewedList = new List<RecentViewItem>();
            List<Book> recentBooks = new List<Book>();

            if (viewedCookie != null)
            {
                try
                {
                    var decoded = HttpUtility.UrlDecode(viewedCookie.Value);
                    viewedList = JsonConvert.DeserializeObject<List<RecentViewItem>>(decoded) ?? new List<RecentViewItem>();

                    // Lấy danh sách ISBN từ cookie
                    var viewedIds = viewedList.Select(v => v.BookId).ToList();

                    // Truy vấn sách tương ứng trong database
                    recentBooks = db.Books
                                    .Where(b => viewedIds.Contains(b.ISBN))
                                    .ToList();

                    // Giữ đúng thứ tự đã xem (mới nhất lên đầu)
                    recentBooks = viewedList
                        .Select(v => recentBooks.FirstOrDefault(b => b.ISBN == v.BookId))
                        .Where(b => b != null)
                        .ToList();
                }
                catch { }
            }

            // ✅ Gửi danh sách sách đã xem gần đây sang ViewBag
            ViewBag.RecentBooks = recentBooks;
            ViewBag.RecentViewed = viewedList;

            return View(model);
        }

        [HttpGet]
        public ActionResult Customer_Search(BookSearchViewModel model, string keyword)
        {
            var loginCheck = RedirectIfNotLoggedIn();
            if (loginCheck != null) return loginCheck;

            var account = GetLoggedInCustomer();
            if (account == null)
                return RedirectToAction("Guest_Login", "Guest_HomePage");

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

            return View("Customer_Search", model);
        }

        [HttpGet]
        public ActionResult Customer_Category(string id)
        {
            var loginCheck = RedirectIfNotLoggedIn();
            if (loginCheck != null) return loginCheck;

            var account = GetLoggedInCustomer();
            if (account == null)
                return RedirectToAction("Guest_Login", "Guest_HomePage");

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
        public ActionResult Customer_BookDetails(string id)
        {
            var loginCheck = RedirectIfNotLoggedIn();
            if (loginCheck != null) return loginCheck;

            var account = GetLoggedInCustomer();
            if (account == null)
                return RedirectToAction("Guest_Login", "Guest_HomePage");

            if (string.IsNullOrEmpty(id)) return HttpNotFound();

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
        #endregion

        // =====================================================
        #region 🛒 CART MANAGEMENT
        // =====================================================
        public ActionResult Customer_ShoppingCart()
        {
            var loginCheck = RedirectIfNotLoggedIn();
            if (loginCheck != null) return loginCheck;

            var account = GetLoggedInCustomer();
            if (account == null)
                return RedirectToAction("Guest_Login", "Guest_HomePage");

            var cart = Session["BookCart"] as List<CartItem> ?? new List<CartItem>();
            ViewBag.CartCount = cart.Sum(c => c.Quantity);
            return View(cart);
        }

        [HttpPost]
        public JsonResult Customer_AddToCart(string id, int quantity = 1)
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

        public ActionResult Customer_RemoveFromCart(string id)
        {
            var loginCheck = RedirectIfNotLoggedIn();
            if (loginCheck != null) return loginCheck;

            var account = GetLoggedInCustomer();
            if (account == null)
                return RedirectToAction("Guest_Login", "Guest_HomePage");

            var cart = Session["BookCart"] as List<CartItem>;
            if (cart != null)
            {
                var item = cart.FirstOrDefault(b => b.Book.ISBN == id);
                if (item != null)
                    cart.Remove(item);

                Session["BookCart"] = cart;
            }
            return RedirectToAction("Customer_ShoppingCart");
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
            return RedirectToAction("Customer_ShoppingCart");
        }

        #endregion

        //Book Rating
        [HttpPost]
        public JsonResult SubmitRating(string isbn, int ratingValue, string comment)
        {
            try
            {
                // Lấy thông tin khách hàng từ Session
                var customerAcc = GetLoggedInCustomer();
                if (customerAcc == null)
                    return Json(new { success = false, message = "Vui lòng đăng nhập để đánh giá." });

                string userEmail = customerAcc.CustomerEmail;

                // Lấy tên khách hàng từ bảng Customer
                var customerName = db.Customers
                    .Where(c => c.CustomerEmail == userEmail)
                    .Select(c => c.CustomerName)
                    .FirstOrDefault() ?? "Người dùng ẩn danh";

                // Kiểm tra đã đánh giá chưa
                var existingRating = db.BookRatings
                    .FirstOrDefault(r => r.CustomerID == customerAcc.CustomerID && r.ISBN == isbn);

                if (existingRating != null)
                {
                    // Cập nhật đánh giá cũ
                    existingRating.RatingValue = ratingValue;
                    existingRating.Comment = comment;
                    existingRating.RatingDate = DateTime.Now;
                }
                else
                {
                    // Tạo mới đánh giá
                    db.BookRatings.Add(new BookRating
                    {
                        CustomerID = customerAcc.CustomerID,
                        ISBN = isbn,
                        RatingValue = ratingValue,
                        Comment = comment,
                        RatingDate = DateTime.Now,
                        CustomerName = customerName
                    });
                }

                db.SaveChanges();

                // Cập nhật điểm trung bình
                var avgRating = db.BookRatings
                    .Where(r => r.ISBN == isbn)
                    .Average(r => (double?)r.RatingValue) ?? 0;

                var book = db.Books.FirstOrDefault(b => b.ISBN == isbn);
                if (book != null)
                {
                    book.BookRate = Math.Round(avgRating, 1);
                    db.SaveChanges();
                }

                return Json(new
                {
                    success = true,
                    message = "Đánh giá của bạn đã được lưu!",
                    avg = Math.Round(avgRating, 1)
                });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "Lỗi: " + ex.Message });
            }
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

        // =====================================================
        // Generate Order
        // =====================================================
        private string GenerateUniqueOrderID()
        {
            using (var db = new BookStoreEntities())
            {
                // Get the current highest OrderReceiptID
                var lastOrder = db.OrderReceipts
                    .OrderByDescending(o => o.OrderReceiptID)
                    .FirstOrDefault();

                int nextNumber = 2500000; // Default starting value

                if (lastOrder != null && lastOrder.OrderReceiptID.StartsWith("OR"))
                {
                    // Extract the numeric part after "OR" (e.g., OR2500000 => 2500000)
                    string numericPart = lastOrder.OrderReceiptID.Substring(2);

                    if (int.TryParse(numericPart, out int lastNumber))
                    {
                        nextNumber = lastNumber + 1;
                    }
                }

                return "OR" + nextNumber.ToString("D7"); // Ensure 7 digits
            }
        }

        private string GenerateOrderDetailID(string orderReceiptID, int index)
        {
            return $"{orderReceiptID}-{index.ToString("D2")}";
        }

        #region Checkout & Confirmation
        public ActionResult Customer_Checkout()
        {
            var loginCheck = RedirectIfNotLoggedIn();
            if (loginCheck != null) return loginCheck;

            var account = GetLoggedInCustomer();
            if (account == null)
                return RedirectToAction("Guest_Login", "Guest_HomePage");

            var cart = Session["BookCart"] as List<CartItem>;
            if (cart == null || !cart.Any())
            {
                TempData["Message"] = "Your shopping cart is empty!";
                return RedirectToAction("Customer_ShoppingCart", "Customer_HomePage");
            }

            // Get detailed customer information
            var customer = db.Customers.FirstOrDefault(c => c.CustomerEmail == account.CustomerEmail);
            if (customer == null)
            {
                TempData["Error"] = "Customer information not found.";
                return RedirectToAction("Guest_Login", "Guest_HomePage");
            }

            ViewBag.CustomerID = account.CustomerID;
            ViewBag.CustomerInfo = customer;

            return View(cart);
        }


        public ActionResult OrderConfirmation(string id)
        {
            var loginCheck = RedirectIfNotLoggedIn();
            if (loginCheck != null) return loginCheck;

            var account = GetLoggedInCustomer();
            if (account == null)
                return RedirectToAction("Guest_Login", "Guest_HomePage");

            if (string.IsNullOrEmpty(id))
                return RedirectToAction("Customer_ShoppingCart", "Customer_HomePage");

            var orderHeader = db.OrderReceipts.FirstOrDefault(o => o.OrderReceiptID == id);
            if (orderHeader == null)
            {
                TempData["ErrorMessage"] = "Order information not found.";
                return RedirectToAction("Customer_ShoppingCart", "Customer_HomePage");
            }

            var details = db.OrderReceiptDetails
                .Where(d => d.OrderReceiptID == id)
                .ToList();

            if (!details.Any())
            {
                TempData["ErrorMessage"] = "No related order details found.";
                return RedirectToAction("Customer_ShoppingCart", "Customer_HomePage");
            }

            ViewBag.OrderHeader = orderHeader;
            return View(details);
        }
        #endregion

        // -------------------------------

        #region Process Order (SAVE TO DATABASE)

        // POST: Payment/ProcessOrder
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult ProcessOrder(string CustomerName, string CustomerPhoneNumber, string CustomerAddress, string PaymentMethod)
        {
            var loginCheck = RedirectIfNotLoggedIn();
            if (loginCheck != null) return loginCheck;

            var account = GetLoggedInCustomer();
            if (account == null)
                return RedirectToAction("Guest_Login", "Guest_HomePage");

            var cart = Session["BookCart"] as List<CartItem>;
            if (cart == null || !cart.Any())
            {
                TempData["Error"] = "Your shopping cart is empty. Cannot place order.";
                return RedirectToAction("Customer_ShoppingCart", "Customer_HomePage");
            }

            // Get CustomerID from the Customers table
            var customer = db.Customers.FirstOrDefault(c => c.CustomerEmail == account.CustomerEmail);
            if (customer == null)
            {
                TempData["Error"] = "Customer information not found.";
                return RedirectToAction("Guest_Login", "Guest_HomePage");
            }

            string customerID = account.CustomerID;
            DateTime orderTime = DateTime.Now;

            // Normalize payment method
            if (!string.IsNullOrEmpty(PaymentMethod) && PaymentMethod.ToUpper() == "VNPAY")
                PaymentMethod = "Visa";

            // Generate unique ID BEFORE transaction for use in both OrderReceipt and OrderReceiptDetails
            string orderReceiptID = GenerateUniqueOrderID();

            using (var transaction = db.Database.BeginTransaction())
            {
                try
                {
                    // 1️⃣ Tạo đơn hàng tổng (OrderReceipt)
                    var orderReceipt = new OrderReceipt
                    {
                        OrderReceiptID = orderReceiptID,
                        CustomerID = customerID,
                        AdminID = null,
                        OrderDate = orderTime,
                        PaymentMethod = PaymentMethod,
                        PaymentStatus = (PaymentMethod == "Visa" ? "Paid" : "Not Paid"),
                        OrderReceiptStatus = "Pending",
                        Price = 0 // Sẽ cập nhật sau khi tính tổng
                    };
                    db.OrderReceipts.Add(orderReceipt);

                    // 2️⃣ Tạo danh sách chi tiết đơn hàng
                    int index = 1;
                    double totalPrice = 0; // Biến lưu tổng giá trị đơn hàng

                    foreach (var item in cart)
                    {
                        var book = db.Books.Find(item.Book.ISBN);
                        if (book == null)
                        {
                            transaction.Rollback();
                            TempData["Error"] = $"Book with ISBN: {item.Book.ISBN} not found.";
                            return RedirectToAction("Customer_Checkout");
                        }

                        if (book.Quantity < item.Quantity)
                        {
                            transaction.Rollback();
                            TempData["Error"] = $"Book '{book.BookTitle}' does not have enough stock (remaining: {book.Quantity}).";
                            return RedirectToAction("Customer_Checkout");
                        }

                        double subTotal = (book.BookPrice ?? 0) * item.Quantity;
                        totalPrice += subTotal; // ✅ cộng dồn giá trị

                        string detailID = GenerateOrderDetailID(orderReceiptID, index++);

                        var orderDetail = new OrderReceiptDetail
                        {
                            OrderReceiptDetailsID = detailID,
                            OrderReceiptID = orderReceiptID,
                            CustomerID = customerID,
                            CustomerName = CustomerName,
                            CustomerPhoneNumber = CustomerPhoneNumber,
                            CustomerAddress = CustomerAddress,
                            AdminID = null,
                            AdminName = null,
                            ISBN = book.ISBN,
                            BookTitle = book.BookTitle,
                            Quantity = item.Quantity,
                            Price = subTotal,
                            PaymentMethod = PaymentMethod,
                            PaymentStatus = (PaymentMethod == "Visa" ? "Paid" : "Not Paid"),
                            OrderReceiptStatus = "Pending",
                            OrderDate = orderTime
                        };

                        db.OrderReceiptDetails.Add(orderDetail);

                        // ✅ Trừ số lượng tồn kho
                        book.Quantity -= item.Quantity;
                        if (book.Quantity <= 0)
                            book.BookStatus = "Unavailable";

                        db.Entry(book).State = EntityState.Modified;
                    }

                    // 3️⃣ Cập nhật tổng tiền vào bảng OrderReceipt
                    orderReceipt.Price = totalPrice;
                    db.Entry(orderReceipt).State = EntityState.Modified;

                    // 4️⃣ Lưu & commit
                    db.SaveChanges();
                    transaction.Commit();

                    // 5️⃣ Dọn giỏ hàng & chuyển hướng
                    Session["BookCart"] = null;
                    Session["CartCount"] = 0;

                    if (PaymentMethod == "COD")
                    {
                        TempData["Success"] = $"Order placed successfully! Order ID: {orderReceiptID}";
                        return RedirectToAction("Customer_OrderHistory", "Customer_HomePage");
                    }
                    else if (PaymentMethod == "Visa")
                    {
                        string orderInfo = $"Payment for order {orderReceiptID}";
                        return RedirectToAction("Pay", "VnPay", new { orderId = orderReceiptID, amount = totalPrice, orderInfo = orderInfo });
                    }

                    TempData["Error"] = "Invalid payment method!";
                    return RedirectToAction("Customer_Checkout");
                }
                catch (Exception ex)
                {
                    transaction.Rollback();
                    string error = ex.InnerException?.InnerException?.Message ?? ex.Message;
                    TempData["Error"] = "Error processing order: " + error;
                    System.Diagnostics.Trace.TraceError("ProcessOrder Error: " + error);
                    return RedirectToAction("Customer_Checkout");
                }
            }
        }
        #endregion

        // =====================================================
        // VNP Payment
        // =====================================================
        public ActionResult Pay(string orderId, double amount, string orderInfo)
        {
            // 1. Configure VNPAY (read from Web.config)
            string vnp_Url = ConfigurationManager.AppSettings["vnp_Url"];
            string vnp_TmnCode = ConfigurationManager.AppSettings["vnp_TmnCode"];
            string vnp_HashSecret = ConfigurationManager.AppSettings["vnp_HashSecret"];
            string vnp_ReturnUrl = ConfigurationManager.AppSettings["vnp_Returnurl"]; // Use localhost:44357 or Ngrok for testing

            if (string.IsNullOrEmpty(vnp_Url) || string.IsNullOrEmpty(vnp_TmnCode) ||
                string.IsNullOrEmpty(vnp_HashSecret) || string.IsNullOrEmpty(orderId))
            {
                TempData["Error"] = "System error: Missing VNPAY configuration or order ID.";
                return RedirectToAction("Customer_Checkout", "Customer_HomePage");
            }

            // 2. Prepare data to send to VNPAY
            VnPayLibrary vnpay = new VnPayLibrary();

            vnpay.AddRequestData("vnp_Version", VnPayLibrary.VERSION);
            vnpay.AddRequestData("vnp_Command", "pay");
            vnpay.AddRequestData("vnp_TmnCode", vnp_TmnCode);

            // Amount must be multiplied by 100
            vnpay.AddRequestData("vnp_Amount", ((long)amount * 100).ToString());

            vnpay.AddRequestData("vnp_CreateDate", DateTime.Now.ToString("yyyy/MM/dd/HH/mm/ss"));
            vnpay.AddRequestData("vnp_CurrCode", "VND");

            // Get client IP
            vnpay.AddRequestData("vnp_IpAddr", Utils.GetIpAddress());

            vnpay.AddRequestData("vnp_Locale", "vn");
            vnpay.AddRequestData("vnp_OrderInfo", orderInfo);
            vnpay.AddRequestData("vnp_OrderType", "other");
            vnpay.AddRequestData("vnp_ReturnUrl", vnp_ReturnUrl);
            vnpay.AddRequestData("vnp_TxnRef", orderId); // Order ID (OrderReceiptID)

            // 3. Create the payment URL and redirect the user
            string paymentUrl = vnpay.CreateRequestUrl(vnp_Url, vnp_HashSecret);
            return Redirect(paymentUrl);
        }

        //---------------------------------------------------------
        // GET: /VnPay/Return - Action to handle VNPAY return result
        public ActionResult Customer_VNPReturn()
        {
            // 1. Check the QueryString
            if (Request.QueryString.Count > 0)
            {
                string vnp_HashSecret = ConfigurationManager.AppSettings["vnp_HashSecret"];
                var vnpay = new VnPayLibrary();

                // Retrieve all parameters returned from VNPAY
                foreach (string s in Request.QueryString)
                {
                    if (!string.IsNullOrEmpty(s) && s.StartsWith("vnp_"))
                    {
                        string value = HttpUtility.UrlDecode(Request.QueryString[s]);
                        vnpay.AddResponseData(s, value);
                    }
                }

                // Get necessary information
                string vnp_SecureHash = vnpay.GetResponseData("vnp_SecureHash");
                string vnp_TxnRef = vnpay.GetResponseData("vnp_TxnRef");
                string vnp_ResponseCode = vnpay.GetResponseData("vnp_ResponseCode");
                string vnp_TransactionStatus = vnpay.GetResponseData("vnp_TransactionStatus");
                string vnp_Amount = vnpay.GetResponseData("vnp_Amount");

                string resultMessage;
                bool isSuccess;

                // 4. Verify the signature (Most Important Step)
                if (vnpay.ValidateSignature(vnp_SecureHash, vnp_HashSecret))
                {
                    var orderHeader = db.OrderReceipts.FirstOrDefault(o => o.OrderReceiptID == vnp_TxnRef);

                    if (orderHeader != null)
                    {
                        // Get the total order amount (in VND) and convert to "cents" for comparison
                        double totalAmount = db.OrderReceiptDetails
                                                .Where(d => d.OrderReceiptID == vnp_TxnRef)
                                                .Sum(d => d.Price ?? 0);

                        long totalAmountInCents = (long)totalAmount * 100;
                        long vnpAmount = long.Parse(vnp_Amount);

                        // 5. Check status and amount
                        if (vnp_ResponseCode == "00" && vnp_TransactionStatus == "00")
                        {
                            // ✅ PAYMENT SUCCESSFUL
                            if (orderHeader.PaymentStatus != "Paid" && vnpAmount == totalAmountInCents)
                            {
                                // Update order status (use lowercase to avoid CHECK constraint issues)
                                orderHeader.PaymentStatus = "Paid";
                                orderHeader.OrderReceiptStatus = "Pending";
                                db.Entry(orderHeader).State = EntityState.Modified;

                                // Update each OrderReceiptDetail
                                var details = db.OrderReceiptDetails.Where(d => d.OrderReceiptID == vnp_TxnRef);
                                foreach (var detail in details)
                                {
                                    detail.PaymentStatus = "Paid";
                                    db.Entry(detail).State = EntityState.Modified;
                                }

                                try
                                {
                                    db.SaveChanges();
                                    resultMessage = $"✅ Payment for order **{vnp_TxnRef}** was successful! Your order is being processed.";
                                    isSuccess = true;
                                }
                                catch (DbUpdateException ex)
                                {
                                    string error = ex.InnerException?.InnerException?.Message ?? ex.Message;
                                    resultMessage = "❌ System Error (DB): Unable to update order status. Please contact support. Details: " + error;
                                    isSuccess = false;
                                }
                            }
                            else if (orderHeader.PaymentStatus == "Paid")
                            {
                                resultMessage = $"✅ Order **{vnp_TxnRef}** has already been paid earlier.";
                                isSuccess = true;
                            }
                            else
                            {
                                resultMessage = "❌ Data Error: The payment amount does not match the order total. Please contact support.";
                                isSuccess = false;
                            }
                        }
                        else
                        {
                            resultMessage = $"❌ Payment for order **{vnp_TxnRef}** failed. VNPAY Error Code: {vnp_ResponseCode}. Please try again.";
                            isSuccess = false;
                        }
                    }
                    else
                    {
                        resultMessage = "❌ Error: Order information not found in the system.";
                        isSuccess = false;
                    }
                }
                else
                {
                    resultMessage = "❌ Security Error: Invalid signature verification. The transaction is not recognized.";
                    isSuccess = false;
                }

                // Save the result message for display
                if (isSuccess)
                {
                    TempData["Success"] = resultMessage;
                }
                else
                {
                    TempData["Error"] = resultMessage;
                }

                return RedirectToAction("Customer_OrderHistory", "Customer_HomePage");
            }

            TempData["Error"] = "❌ Invalid access.";
            return RedirectToAction("Customer_Home", "Customer_HomePage");
        }

        // =====================================================
        #region 👤 ACCOUNT MANAGEMENT
        // =====================================================
        public ActionResult Customer_Account()
        {
            var loginCheck = RedirectIfNotLoggedIn();
            if (loginCheck != null) return loginCheck;

            var account = GetLoggedInCustomer();
            if (account == null)
                return RedirectToAction("Guest_Login", "Guest_HomePage");

            var email = account.CustomerEmail;
            var data = (from ca in db.CustomerAccounts
                        join c in db.Customers on ca.CustomerEmail equals c.CustomerEmail
                        where ca.CustomerEmail == email
                        select new ViewCustomerProfile
                        {
                            CustomerID = ca.CustomerID,
                            CustomerEmail = ca.CustomerEmail,
                            CustomerName = c.CustomerName,
                            CustomerAddress = c.CustomerAddress,
                            CustomerPhoneNumber = c.CustomerPhoneNumber,
                            Position = ca.Position,
                            AccountStatus = ca.AccountStatus
                        }).FirstOrDefault();

            return View(data);
        }
        
        [HttpGet]
        public ActionResult Customer_Account_EditInformation(string id)
        {
            var loginCheck = RedirectIfNotLoggedIn();
            if (loginCheck != null) return loginCheck;

            var account = db.CustomerAccounts.FirstOrDefault(ca => ca.CustomerID == id);
            if (account == null) return HttpNotFound();

            var customer = db.Customers.FirstOrDefault(c => c.CustomerEmail == account.CustomerEmail);
            if (customer == null) return HttpNotFound();

            var model = new ViewCustomerProfile
            {
                CustomerID = account.CustomerID,
                CustomerEmail = account.CustomerEmail,
                CustomerName = customer.CustomerName,
                CustomerAddress = customer.CustomerAddress,
                CustomerPhoneNumber = customer.CustomerPhoneNumber,
                CustomerPassword = account.CustomerPassword
            };

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Customer_Account_EditInformation(ViewCustomerProfile model)
        {
            var loginCheck = RedirectIfNotLoggedIn();
            if (loginCheck != null) return loginCheck;

            if (!ModelState.IsValid) return View(model);

            var account = db.CustomerAccounts.FirstOrDefault(ca => ca.CustomerID == model.CustomerID);
            var customer = db.Customers.FirstOrDefault(c => c.CustomerEmail == account.CustomerEmail);

            if (account == null || customer == null) return HttpNotFound();

            // Update profile info
            customer.CustomerName = model.CustomerName;
            customer.CustomerAddress = model.CustomerAddress;
            customer.CustomerPhoneNumber = model.CustomerPhoneNumber;

            // ✅ Update password if user entered new one
            if (!string.IsNullOrEmpty(model.CustomerPassword))
            {
                account.CustomerPassword = GetMD5(model.CustomerPassword); // mã hóa giống ForgotPassword
            }

            db.SaveChanges();

            TempData["SuccessMessage"] = "Your information has been updated successfully!";
            return RedirectToAction("Customer_Account");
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

        public ActionResult Customer_About()
        {
            var loginCheck = RedirectIfNotLoggedIn();
            if (loginCheck != null) return loginCheck;

            var account = GetLoggedInCustomer();
            if (account == null)
                return RedirectToAction("Guest_Login", "Guest_HomePage");

            return View();
        }

        // =====================================================
        #region 📦 ORDER HISTORY & CANCELLATION
        // =====================================================
        public ActionResult Customer_OrderHistory()
        {
            var loginCheck = RedirectIfNotLoggedIn();
            if (loginCheck != null) return loginCheck;

            var customer = GetLoggedInCustomer();
            if (customer == null)
                return RedirectToAction("Guest_Login", "Guest_HomePage");

            var orders = db.OrderReceipts
                           .Where(o => o.CustomerID == customer.CustomerID)
                           .OrderByDescending(o => o.OrderDate)
                           .ToList();

            return View("Customer_OrderHistory", orders);
        }

        public ActionResult Customer_OrderDetails(string id)
        {
            var customer = GetLoggedInCustomer();
            if (customer == null)
                return RedirectToAction("Guest_Login", "Guest_HomePage");

            var order = db.OrderReceipts.FirstOrDefault(o => o.OrderReceiptID == id && o.CustomerID == customer.CustomerID);
            if (order == null)
            {
                TempData["ErrorMessage"] = "Order not found.";
                return RedirectToAction("Customer_OrderHistory");
            }

            var details = db.OrderReceiptDetails.Where(d => d.OrderReceiptID == id).ToList();
            var adminName = details.FirstOrDefault()?.AdminName ?? "No admin assigned";

            var viewModel = new OrderDetailsViewModel
            {
                Order = order,
                Details = details,
                CanCancel = order.OrderReceiptStatus == "Pending",
                AdminName = adminName
            };

            return View("Customer_OrderDetails", viewModel);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Customer_OrderConfirmCancel(string id)
        {
            var loginCheck = RedirectIfNotLoggedIn();
            if (loginCheck != null) return loginCheck;

            var customer = GetLoggedInCustomer();
            if (customer == null)
                return RedirectToAction("Guest_Login", "Guest_HomePage");

            var order = db.OrderReceipts.FirstOrDefault(o => o.OrderReceiptID == id && o.CustomerID == customer.CustomerID);
            if (order == null)
            {
                TempData["ErrorMessage"] = "Order not found.";
                return RedirectToAction("Customer_OrderHistory");
            }

            if (order.OrderReceiptStatus != "Pending")
            {
                TempData["ErrorMessage"] = $"Cannot cancel order. Current status: {order.OrderReceiptStatus}.";
                return RedirectToAction("Customer_OrderDetails", new { id });
            }

            try
            {
                order.OrderReceiptStatus = "Cancel (Pending)";
                var details = db.OrderReceiptDetails.Where(d => d.OrderReceiptID == id).ToList();
                foreach (var detail in details)
                    detail.OrderReceiptStatus = "Cancel (Pending)";

                db.SaveChanges();
                TempData["SuccessMessage"] = $"Cancellation request for order #{id} submitted successfully.";
                return RedirectToAction("Customer_OrderDetails", new { id });
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = "Error Pending cancellation: " + ex.Message;
                return RedirectToAction("Customer_OrderDetails", new { id });
            }
        }
        #endregion

        public ActionResult Customer_Logout()
        {
            Session.Clear();
            return RedirectToAction("Guest_Home", "Guest_HomePage");
        }


        //
        // GET: /Customer_Refund/Customer_Refund
        //
        public ActionResult Customer_Refund()
        {
            var loginCheck = RedirectIfNotLoggedIn();
            if (loginCheck != null) return loginCheck;

            var customer = GetLoggedInCustomer();
            if (customer == null)
                return RedirectToAction("Guest_Login", "Guest_HomePage");

            // 1. Lọc đơn hàng theo điều kiện: (CustomerID khớp với Session) + Visa + Paid + Cancel (Pending)
            var orders = db.OrderReceipts
                .Include(o => o.OrderReceiptDetails)
                .Where(o =>
                    o.PaymentMethod == "Visa" &&
                    o.PaymentStatus == "Paid" &&
                    o.OrderReceiptStatus == "Cancel (Pending)"
                )
                .ToList();

            // 2. Chuyển đổi sang ViewModel
            var viewModel = orders.Select(o => new RefundOrderViewModel
            {
                OrderReceiptID = o.OrderReceiptID,
                OrderDate = o.OrderDate ?? DateTime.Now,
                OrderReceiptStatus = o.OrderReceiptStatus,
                TotalAmount = o.OrderReceiptDetails.Sum(d => (d.Price ?? 0) * (d.Quantity ?? 0)),
                BankName = o.BankName,
                AccountNumber = o.AccountNumber,
                BeneficiaryName = o.BeneficiaryName
            }).ToList();

            // 3. FIX LỖI VIEW: Chỉ định rõ vị trí View (do View nằm trong Views/Order/)
            return View("~/Views/Customer_HomePage/Customer_Refund.cshtml", viewModel);
        }

        //
        // POST: /Customer_Refund/SubmitBankInfo
        //
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult SubmitBankInfo(BankInfoInputModel model)
        {
            var loginCheck = RedirectIfNotLoggedIn();
            if (loginCheck != null) return loginCheck;

            var customer = GetLoggedInCustomer();
            if (customer == null)
                return RedirectToAction("Guest_Login", "Guest_HomePage");

            if (!ModelState.IsValid)
            {
                TempData["ErrorMessage"] = "Vui lòng nhập đầy đủ và đúng định dạng thông tin ngân hàng.";
                return RedirectToAction("Customer_Refund");
            }

            var order = db.OrderReceipts
                .Include(o => o.OrderReceiptDetails)
                .SingleOrDefault(o => o.OrderReceiptID == model.OrderReceiptID);

            // Kiểm tra bảo mật và điều kiện
            if (order == null) // Kiểm tra bằng ID từ Session
            {
                TempData["ErrorMessage"] = "Đơn hàng không hợp lệ hoặc không thuộc về bạn.";
                return RedirectToAction("Customer_Refund");
            }

            // ĐỒNG BỘ LOGIC: Chỉ xử lý nếu đơn hàng đang ở trạng thái cho phép nhập TK hoàn tiền
            if (order.OrderReceiptStatus != "Cancel (Pending)" && order.OrderReceiptStatus != "Refund (Pending)")
            {
                TempData["ErrorMessage"] = $"Đơn hàng đang ở trạng thái {order.OrderReceiptStatus} và không thể hoàn tiền.";
                return RedirectToAction("Customer_Refund");
            }

            try
            {
                // 2. Cập nhật thông tin ngân hàng
                order.BankName = model.BankName;
                order.AccountNumber = model.AccountNumber;
                order.BeneficiaryName = model.BeneficiaryName;

                foreach (var detail in order.OrderReceiptDetails)
                {
                    detail.BankName = model.BankName;
                    detail.AccountNumber = model.AccountNumber;
                    detail.BeneficiaryName = model.BeneficiaryName;
                }

                // CẬP NHẬT TRẠNG THÁI: Chuyển sang 'Refund (Pending)' để chờ Admin xử lý
                order.OrderReceiptStatus = "Refund (Pending)";

                db.SaveChanges();

                TempData["SuccessMessage"] = "Thông tin ngân hàng đã được lưu thành công! Đơn hàng đã được chuyển sang trạng thái chờ xử lý hoàn tiền.";
                return RedirectToAction("Customer_Refund");
            }
            catch (Exception ex)
            {
                // Ghi log lỗi
                TempData["ErrorMessage"] = "Đã xảy ra lỗi hệ thống khi lưu thông tin. Vui lòng thử lại. Chi tiết lỗi: " + ex.Message;
                return RedirectToAction("Customer_Refund");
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
