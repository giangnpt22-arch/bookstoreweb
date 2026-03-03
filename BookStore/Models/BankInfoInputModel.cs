using System.ComponentModel.DataAnnotations;
namespace BookStore.Models
{
    public class BankInfoInputModel
    {
        [Required]
        public string OrderReceiptID { get; set; }

        [Required(ErrorMessage = "Vui lòng nhập Tên Ngân Hàng.")]
        [StringLength(100)]
        public string BankName { get; set; }

        [Required(ErrorMessage = "Vui lòng nhập Số Tài Khoản.")]
        [StringLength(50)]
        public string AccountNumber { get; set; }

        [Required(ErrorMessage = "Vui lòng nhập Tên Người Thụ Hưởng.")]
        [StringLength(100)]
        public string BeneficiaryName { get; set; }
    }
}