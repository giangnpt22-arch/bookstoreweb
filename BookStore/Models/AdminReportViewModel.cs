using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace BookStore.Models
{
    public class AdminReportViewModel
    {
        public string ReportTitle { get; set; }
        public double TotalRevenue { get; set; }
        public int TotalOrders { get; set; }
        public int TotalCustomers { get; set; }
        public List<OrderReceipt> Orders { get; set; }
        public DateTime GeneratedAt { get; set; } = DateTime.Now;
    }
}
