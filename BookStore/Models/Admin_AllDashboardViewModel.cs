using System.Collections.Generic;

namespace BookStore.Models
{
    public class Admin_AllDashboardViewModel
    {
        public int TotalCustomers { get; set; }
        public int TotalOrders { get; set; }
        public double TotalRevenue { get; set; }

        // ✅ Top 10 Book bán chạy
        public List<PopularBookViewModel> PopularBooks { get; set; }
    }

    public class PopularBookViewModel
    {
        public string BookTitle { get; set; }
        public int Quantity { get; set; }
    }
}
