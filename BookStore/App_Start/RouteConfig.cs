using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Web.Routing;

namespace BookStore
{
    public class RouteConfig
    {
        public static void RegisterRoutes(RouteCollection routes)
        {
            routes.IgnoreRoute("{resource}.axd/{*pathInfo}");

            #region--  About
            routes.MapRoute(
               name: "AboutVN",
               url: "ve-chung-toi",
               defaults: new { controller = "Guest_HomePage", action = "Guest_About", id = UrlParameter.Optional }
           );
            routes.MapRoute(
               name: "AboutEN",
               url: "about-us",
               defaults: new { controller = "Guest_HomePage", action = "Guest_About", id = UrlParameter.Optional }
           );
            #endregion


            // ✅ Route cho Admin Dashboard
            routes.MapRoute(
                name: "AdminDashboard",
                url: "{controller}/{action}/{id}",
                defaults: new { controller = "Admin_HomePage", action = "Admin_Dashboard" }
            );

            // ✅ Route cho Quản lý đơn hàng
            routes.MapRoute(
                name: "AdminOrders",
                url: "{controller}/{action}/{id}",
                defaults: new { controller = "Admin_HomePage", action = "Admin_ManageReceiptOrders" }
            );
            routes.MapRoute(
                name: "Default",
                url: "{controller}/{action}/{id}",
                defaults: new { controller = "Guest_HomePage", action = "Guest_Home", id = UrlParameter.Optional }
            );

        }
    }
}
