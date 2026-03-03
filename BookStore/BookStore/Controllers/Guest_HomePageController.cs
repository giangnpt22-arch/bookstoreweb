using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using BookStore.Models;

namespace BookStore.Controllers
{
    public class Guest_HomePageController : Controller
    {
        // GET: Guest_HomePage
        public ActionResult Guest_Home()
        {
            return View();
        }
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

        [HttpPost]
        public ActionResult Guest_Register(CustomerAccount model)
        {
            if (ModelState.IsValid)
            {
                using (var db = new BookStoreEntities())
                {
                    // kiểm tra email đã tồn tại
                    var exist = db.CustomerAccounts.FirstOrDefault(c => c.CustomerEmail == model.CustomerEmail);
                    if (exist != null)
                    {
                        ViewBag.Error = "Email already exists";
                        return View();
                    }

                    // thiết lập mặc định cho khách đăng ký
                    model.Position = "Customer";
                    model.AccountStatus = "Valid";

                    db.CustomerAccounts.Add(model);
                    db.SaveChanges();
                }
                return RedirectToAction("Guest_Login");
            }
            return View();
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
                var userCus = db.CustomerAccounts.FirstOrDefault(c => c.CustomerEmail == email && c.CustomerPassword == password && c.AccountStatus == "Valid");
                if (userCus != null)
                {
                    Session["Customer"] = userCus;
                    return RedirectToAction("Customer_Home", "Customer_HomePage");
                }

                var userAd = db.AdminAccounts.FirstOrDefault(a => a.AdminEmail == email && a.AdminPassword == password && a.AccountStatus == "Valid");
                if (userAd != null)
                {
                    Session["Admin"] = userAd;
                    return RedirectToAction("Admin_Home", "Admin_HomePage");
                }

                ViewBag.Error = "Invalid email or password";
                return View();

            }
        }
    }
}