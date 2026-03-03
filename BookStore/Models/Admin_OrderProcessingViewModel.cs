using System;

namespace BookStore.Models
{
    public class Admin_OrderProcessingViewModel
    {
        public string OrderReceiptDetailsID { get; set; }
        public string OrderReceiptID { get; set; }
        public double? Price { get; set; }
        public DateTime? OrderDate { get; set; }
        public string Status { get; set; }
        public string CustomerID { get; set; }
        public string PaymentMethod { get; set; }
        public string PaymentStatus { get; set; }
        public string OrderReceiptStatus { get; set; }
    }
}
