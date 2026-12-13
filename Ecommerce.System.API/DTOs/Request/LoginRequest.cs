
namespace Ecommerce.System.API.DTOs.Request
{
    public class LoginRequest
    {
        public string UserNameorEmail { get; set; }
        [DataType(DataType.Password)]
        public string Password { get; set; }
        public bool RememberMe { get; set; }
    }
}
