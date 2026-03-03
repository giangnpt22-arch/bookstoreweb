using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace BookStore.Models
{
    public class OrderDetailsViewModel
    {
        public OrderReceipt Order { get; set; }
        public List<OrderReceiptDetail> Details { get; set; }
        public bool CanCancel { get; set; }
        public string AdminName { get; set; }
    }

}