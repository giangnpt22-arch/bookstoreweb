using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace BookStore.Models
{
    public class RecentViewItem
    {
        public string BookId { get; set; }
        public DateTime ViewedAt { get; set; }
    }
}