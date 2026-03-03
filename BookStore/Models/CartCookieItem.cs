using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace BookStore.Models
{
    public class CartCookieItem
    {
        public string ISBN { get; set; }
        public int Quantity { get; set; }
    }
}