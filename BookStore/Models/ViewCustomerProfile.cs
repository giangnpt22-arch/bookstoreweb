using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace BookStore.Models
{
    public class ViewCustomerProfile
    {
        public string CustomerID { get; set; }
        public string CustomerEmail { get; set; }
        public string CustomerName { get; set; }
        public string CustomerAddress { get; set; }
        public string CustomerPhoneNumber { get; set; }
        public string Position { get; set; }
        public string AccountStatus { get; set; }
        public string CustomerPassword { get; set; }
    }
}