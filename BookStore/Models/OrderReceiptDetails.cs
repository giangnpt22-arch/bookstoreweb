using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace BookStore.Models
{
    public partial class OrderReceiptDetails
    {
        public string OrderReceiptDetailsID { get; set; }
        public string OrderReceiptID { get; set; }
        public string CustomerID { get; set; }
        public string CustomerName { get; set; }
        public string AdminID { get; set; }
        public string AdminName { get; set; }
        public string CustomerPhoneNumber { get; set; }
        public string CustomerAddress { get; set; }
        public Nullable<System.DateTime> OrderDate { get; set; }
        public string ISBN { get; set; }
        public string BookTitle { get; set; }
        public Nullable<int> Quantity { get; set; }
        public string PaymentMethod { get; set; }
        public string PaymentStatus { get; set; }
        public string OrderReceiptStatus { get; set; }
        public Nullable<double> Price { get; set; }

        public virtual AdminAccount AdminAccount { get; set; }
        public virtual Book Book { get; set; }
        public virtual CustomerAccount CustomerAccount { get; set; }
        public virtual OrderReceipt OrderReceipt { get; set; }
    }
}