using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace BookStore.Models
{
    public class Admin_OrderReceiptDetails
    {
        public int OrderReceiptID { get; set; }
        public int CustomerID { get; set; }
        public string CustomerName { get; set; }
        public int CustomerPhoneNumber { get; set; }
        public string CustomerAddress { get; set; }
        public DateTime OrderDate { get; set; }
        public int ISBN { get; set; }
        public string BookTitle { get; set; }
        public int Quantity { get; set; }
        public Boolean PaymentMethod { get; set; }
        public Boolean OrderReceiptStatus { get; set; }
        public float Price { get; set; }
    }
}
