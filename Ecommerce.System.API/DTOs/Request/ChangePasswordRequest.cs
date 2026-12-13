namespace Ecommerce.System.API.DTOs.Request
{
    public class ChangePasswordRequest
    {
        [DataType(DataType.Password)]
        public string? CurrentPassword { get; set; }


        [DataType(DataType.Password)]
        public string? NewPassword { get; set; }

        [DataType(DataType.Password), Compare("NewPassword")]
        public string? ConfirmPassword { get; set; }
    }
}
