using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.ConstrainedExecution;
using System.Web;
using System.Web.Helpers;
using System.Web.Mvc;
using BookStore.Models;

namespace BookStore.Controllers
{
    public class Customer_HomePageController : Controller
    {
        // GET: Customer_HomePage
        public ActionResult Customer_Home()
        {
            if (Session["Customer"] == null)
            {
                return RedirectToAction("Guest_Login", "Guest_HomePage");
            }
            return View();
        }
        public ActionResult Customer_About()
        {
            if (Session["Customer"] == null)
            {
                return RedirectToAction("Guest_Login", "Guest_HomePage");
            }
            return View();
        }
        public ActionResult Customer_Account()
        {
            if (Session["customer"] == null)
            {
                return RedirectToAction("Guest_Login", "Guest_HomePage");
            }

            var email = ((CustomerAccount)Session["customer"]).CustomerEmail;

            using (var db = new BookStoreEntities())
            {
                var data = (from ca in db.CustomerAccounts
                            join c in db.Customers on ca.CustomerEmail equals c.CustomerEmail
                            where ca.CustomerEmail == email
                            select new ViewCustomerProfile
                            {
                                CustomerEmail = ca.CustomerEmail,
                                CustomerName = c.CustomerName,
                                CustomerAddress = c.CustomerAddress,
                                CustomerPhoneNumber = c.CustomerPhoneNumber,
                                Position = ca.Position,
                                AccountStatus = ca.AccountStatus
                            }).FirstOrDefault();

                return View(data);
            }
        }


        public ActionResult Customer_Category()
        {
            if (Session["Customer"] == null)
            {
                return RedirectToAction("Guest_Login", "Guest_HomePage");
            }
            return View();
        }

        public ActionResult Customer_Contact()
        {
            if (Session["Customer"] == null)
            {
                return RedirectToAction("Guest_Login", "Guest_HomePage");
            }
            return View();
        }

        public ActionResult Customer_ShoppingCart()
        {
            if (Session["Customer"] == null)
            {
                return RedirectToAction("Guest_Login", "Guest_HomePage");
            }
            return View();
        }

    }
}