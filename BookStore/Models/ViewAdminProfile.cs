using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace BookStore.Models
{
    public class ViewAdminProfile
    {
        public string AdminID { get; set; }
        public string AdminEmail { get; set; }
        public string AdminName { get; set; }
        public string AdminAddress { get; set; }
        public string AdminPhoneNumber { get; set; }
        public string Position { get; set; }
        public string AccountStatus { get; set; }
        public string AdminPassword { get; set; }
    }
}