using BookStore.Models;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.Entity;
using System.Data.Entity.Infrastructure;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using vnpay_cs;

public class VnPayController : Controller
{
    private BookStoreEntities db = new BookStoreEntities();

    // GET: /VnPay/Pay
    public ActionResult Pay(string orderId, double amount, string orderInfo)
    {
        // 1. Cấu hình VNPAY (Lấy từ Web.config)
        string vnp_Url = ConfigurationManager.AppSettings["vnp_Url"];
        string vnp_TmnCode = ConfigurationManager.AppSettings["vnp_TmnCode"];
        string vnp_HashSecret = ConfigurationManager.AppSettings["vnp_HashSecret"];
        string vnp_ReturnUrl = ConfigurationManager.AppSettings["vnp_Returnurl"]; // Sử dụng cổng localhost:44357 hoặc Ngrok

        if (string.IsNullOrEmpty(vnp_Url) || string.IsNullOrEmpty(vnp_TmnCode) || string.IsNullOrEmpty(vnp_HashSecret) || string.IsNullOrEmpty(orderId))
        {
            TempData["Error"] = "Lỗi hệ thống: Thiếu thông tin cấu hình VNPAY hoặc mã đơn hàng.";
            return RedirectToAction("Customer_Checkout", "Customer_HomePage");
        }

        // 2. Chuẩn bị dữ liệu gửi sang VNPAY
        VnPayLibrary vnpay = new VnPayLibrary();

        vnpay.AddRequestData("vnp_Version", VnPayLibrary.VERSION);
        vnpay.AddRequestData("vnp_Command", "pay");
        vnpay.AddRequestData("vnp_TmnCode", vnp_TmnCode);

        // Số tiền phải nhân 100
        vnpay.AddRequestData("vnp_Amount", ((long)amount * 100).ToString());

        vnpay.AddRequestData("vnp_CreateDate", DateTime.Now.ToString("yyyyMMddHHmmss"));
        vnpay.AddRequestData("vnp_CurrCode", "VND");

        // Lấy IP khách hàng
        vnpay.AddRequestData("vnp_IpAddr", Utils.GetIpAddress());

        vnpay.AddRequestData("vnp_Locale", "vn");
        vnpay.AddRequestData("vnp_OrderInfo", orderInfo);
        vnpay.AddRequestData("vnp_OrderType", "other");
        vnpay.AddRequestData("vnp_ReturnUrl", vnp_ReturnUrl);
        vnpay.AddRequestData("vnp_TxnRef", orderId); // Mã đơn hàng (orderReceiptID)

        // 3. Tạo URL và chuyển hướng
        string paymentUrl = vnpay.CreateRequestUrl(vnp_Url, vnp_HashSecret);

        return Redirect(paymentUrl);
    }

    //---------------------------------------------------------

    // GET: /VnPay/Return - Action xử lý kết quả VNPAY
    public ActionResult Return()
    {
        // 1. Kiểm tra QueryString
        if (Request.QueryString.Count > 0)
        {
            string vnp_HashSecret = ConfigurationManager.AppSettings["vnp_HashSecret"];
            var vnpay = new VnPayLibrary();

            // Lấy dữ liệu VNPAY trả về
            foreach (string s in Request.QueryString)
            {
                if (!string.IsNullOrEmpty(s) && s.StartsWith("vnp_"))
                {
                    string value = HttpUtility.UrlDecode(Request.QueryString[s]);
                    vnpay.AddResponseData(s, value);
                }
            }

            // Lấy các thông tin cần thiết
            string vnp_SecureHash = vnpay.GetResponseData("vnp_SecureHash");
            string vnp_TxnRef = vnpay.GetResponseData("vnp_TxnRef");
            string vnp_ResponseCode = vnpay.GetResponseData("vnp_ResponseCode");
            string vnp_TransactionStatus = vnpay.GetResponseData("vnp_TransactionStatus");
            string vnp_Amount = vnpay.GetResponseData("vnp_Amount");

            // Khởi tạo biến thông báo
            string resultMessage;
            bool isSuccess;

            // 4. Kiểm tra chữ ký (Quan trọng nhất)
            if (vnpay.ValidateSignature(vnp_SecureHash, vnp_HashSecret))
            {
                var orderHeader = db.OrderReceipts.FirstOrDefault(o => o.OrderReceiptID == vnp_TxnRef);

                if (orderHeader != null)
                {
                    // Lấy tổng tiền đơn hàng (VNĐ) và chuyển sang Cent để so sánh
                    double totalAmount = db.OrderReceiptDetails
                                            .Where(d => d.OrderReceiptID == vnp_TxnRef)
                                            .Sum(d => d.Price ?? 0);

                    long totalAmountInCents = (long)totalAmount * 100;
                    long vnpAmount = long.Parse(vnp_Amount);

                    // 5. Kiểm tra trạng thái và số tiền
                    if (vnp_ResponseCode == "00" && vnp_TransactionStatus == "00")
                    {
                        // **THANH TOÁN THÀNH CÔNG**
                        if (orderHeader.PaymentStatus != "Paid" && vnpAmount == totalAmountInCents)
                        {
                            // CẬP NHẬT TRẠNG THÁI (SỬ DỤNG CHỮ THƯỜNG để tránh lỗi CHECK constraint)
                            orderHeader.PaymentStatus = "Paid";
                            orderHeader.OrderReceiptStatus = "Pending";
                            db.Entry(orderHeader).State = EntityState.Modified;

                            // Cập nhật OrderReceiptDetails
                            var details = db.OrderReceiptDetails.Where(d => d.OrderReceiptID == vnp_TxnRef);
                            foreach (var detail in details)
                            {
                                detail.PaymentStatus = "Paid";
                                db.Entry(detail).State = EntityState.Modified;
                            }


                            try
                            {
                                db.SaveChanges();
                                resultMessage = $"✅ Thanh toán đơn hàng **{vnp_TxnRef}** thành công! Đơn hàng đang được xử lý.";
                                isSuccess = true;
                            }
                            catch (DbUpdateException ex)
                            {

                                string error = ex.InnerException?.InnerException?.Message ?? ex.Message;
                                resultMessage = "❌ Lỗi hệ thống (DB): Không thể cập nhật trạng thái đơn hàng. Vui lòng liên hệ hỗ trợ. Chi tiết: " + error;
                                isSuccess = false;
                            }
                        }
                        else if (orderHeader.PaymentStatus == "Paid")
                        {

                            resultMessage = $"✅ Đơn hàng **{vnp_TxnRef}** đã được thanh toán trước đó.";
                            isSuccess = true;
                        }
                        else
                        {

                            resultMessage = "❌ Lỗi dữ liệu: Số tiền thanh toán không khớp với đơn hàng. Vui lòng liên hệ hỗ trợ.";
                            isSuccess = false;
                        }
                    }
                    else
                    {

                        resultMessage = $"❌ Giao dịch đơn hàng **{vnp_TxnRef}** thất bại. Mã lỗi VNPAY: {vnp_ResponseCode}. Vui lòng thử lại.";
                        isSuccess = false;
                    }
                }
                else
                {

                    resultMessage = "❌ Lỗi: Không tìm thấy thông tin đơn hàng trong hệ thống.";
                    isSuccess = false;
                }
            }
            else
            {

                resultMessage = "❌ Lỗi bảo mật: Lỗi xác thực chữ ký (Invalid Signature). Giao dịch không được công nhận.";
                isSuccess = false;
            }


            if (isSuccess)
            {
                TempData["Success"] = resultMessage;
            }
            else
            {
                TempData["Error"] = resultMessage;
            }


            return RedirectToAction("Customer_OrderHistory", "Customer_HomePage");
        }


        TempData["Error"] = "❌ Truy cập không hợp lệ.";
        return RedirectToAction("Customer_Home", "Customer_HomePage");
    }
}