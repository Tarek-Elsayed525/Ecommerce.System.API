namespace Ecommerce.System.API.DTOs.Request
{
    public class VerifyOTPRequest
    {
        public string OTPCode { get; set; }
        public string UserId { get; set; }
    }
}
