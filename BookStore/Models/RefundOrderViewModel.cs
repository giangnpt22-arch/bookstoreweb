using System;
namespace BookStore.Models
{
    public class RefundOrderViewModel
    {
        public string OrderReceiptID { get; set; }
        public DateTime OrderDate { get; set; }
        public string OrderReceiptStatus { get; set; }
        public double TotalAmount { get; set; }
        public string BankName { get; set; }
        public string AccountNumber { get; set; }
        public string BeneficiaryName { get; set; }

        public bool HasBankInfo { get; set; }
    }
}