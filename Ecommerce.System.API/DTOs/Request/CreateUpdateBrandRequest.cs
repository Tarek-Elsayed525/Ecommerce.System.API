namespace Ecommerce.System.API.DTOs.Request
{
    public class CreateUpdateBrandRequest
    {
        public string Name { get; set; }
        public string? Description { get; set; }
        public bool Status { get; set; }
        public IFormFile? Logo { get; set; }

    }
}
