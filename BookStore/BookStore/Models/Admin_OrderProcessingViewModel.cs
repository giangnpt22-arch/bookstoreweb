using System;

namespace BookStore.Models
{
    public class Admin_OrderProcessingViewModel
    {
        public string OrderReceiptDetailsID { get; set; }
        public string OrderReceiptID { get; set; }
        public string CustomerName { get; set; }
        public string BookTitle { get; set; }
        public int? Quantity { get; set; }
        public double? Price { get; set; }
        public DateTime? OrderDate { get; set; }
        public string Status { get; set; }
    }
}