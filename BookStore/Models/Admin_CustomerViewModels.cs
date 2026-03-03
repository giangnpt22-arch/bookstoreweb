// Models/Admin_CustomerViewModels.cs
using System;
using System.Collections.Generic;

namespace BookStore.Models
{
    public class Admin_CustomerManagementViewModel
    {
        public string CustomerID { get; set; }
        public string CustomerName { get; set; }
        public string CustomerEmail { get; set; }
        public string CustomerPhoneNumber { get; set; }
        public string AccountStatus { get; set; }
    }

    public class Admin_OrderHistoryViewModel
    {
        public string OrderReceiptID { get; set; }
        public DateTime? OrderDate { get; set; }
        public string PaymentMethod { get; set; }
        public string Status { get; set; }
        public double TotalPrice { get; set; }
    }

    public class Admin_CustomerDetailViewModel
    {
        public string CustomerID { get; set; }
        public string CustomerName { get; set; }
        public string CustomerEmail { get; set; }
        public string CustomerPhoneNumber { get; set; }
        public string CustomerAddress { get; set; }
        public string AccountStatus { get; set; }
        public List<Admin_OrderHistoryViewModel> Orders { get; set; }
    }
}
