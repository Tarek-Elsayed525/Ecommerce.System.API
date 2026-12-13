namespace Ecommerce.System.API.DTOs.Response
{
    public class ProfileResponse
    {
        public string? Name { get; set; }
        [EmailAddress, DataType(DataType.EmailAddress)]
        public string? Email { get; set; }
        public string? Address { get; set; }
        public string? PhoneNumber { get; set; }



    }
}
