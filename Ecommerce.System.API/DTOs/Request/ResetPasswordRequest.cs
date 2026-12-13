
namespace Ecommerce.System.API.DTOs.Request
{
    public class ResetPasswordRequest
    {

        [DataType(DataType.Password)]
        public string NewPassword { get; set; }
        [DataType(DataType.Password), Compare("NewPassword")]
        public string ConfirmPassword { get; set; }
        public string Token { get; set; }
        public string UserId { get; set; }
    }
}
