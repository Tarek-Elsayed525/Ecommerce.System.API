using Ecommerce.System.API.DBSeeding;
using Ecommerce.System.API.DTOs.Request;
using Ecommerce.System.API.DTOs.Response;
using Ecommerce.System.API.Reposetories;
using Mapster;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Ecommerce.System.API.Areas.Admin
{
    [Area("Admin")]
    [Route("api/[area]/[controller]")]
    [ApiController]
    [Authorize(Roles = $"{CD.ADMIN},{CD.SUPER_ADMIN}")]
    public class BrandController : ControllerBase
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly string _imagesFolderPath;

        public BrandController(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
            _imagesFolderPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "Admin", "img");
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var brands = await _unitOfWork.Brands.GetAllAsync();

            return Ok(new ApiResponse<IEnumerable<Brand>>
            {
                IsSuccess = true,
                Message = "Success",
                Data = brands
            });
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetOne(int id)
        {
            if (id <= 0)
            {
                return BadRequest(new ApiResponse<Brand>
                {
                    IsSuccess = false,
                    Message = "Invalid Id",
                    Data = null
                });
            }

            var brand = await _unitOfWork.Brands.GetOneAsync(b => b.Id == id);
            if (brand == null)
            {
                return NotFound(new ApiResponse<Brand>
                {
                    IsSuccess = false,
                    Message = "Brand not found",
                    Data = null
                });
            }

            return Ok(new ApiResponse<Brand>
            {
                IsSuccess = true,
                Message = "Success",
                Data = brand
            });
        }

        [HttpPost]
        [Consumes("multipart/form-data")]
        public async Task<IActionResult> Create([FromForm] CreateUpdateBrandRequest createUpdateBrandRequest)
        {
            string? savedFileName = await SaveLogoAsync(createUpdateBrandRequest.Logo);

            var brand = createUpdateBrandRequest.Adapt<Brand>();
            brand.Logo = savedFileName;

            await _unitOfWork.Brands.AddAsync(brand);
            await _unitOfWork.CommitAsync();

            return CreatedAtAction(nameof(GetOne), new { id = brand.Id }, new ApiResponse<Brand>
            {
                IsSuccess = true,
                Message = "Brand created successfully",
                Data = brand
            });
        }

        [HttpPut("{id}")]
        [Consumes("multipart/form-data")]
        public async Task<IActionResult> Update(int id, [FromForm] CreateUpdateBrandRequest createUpdateBrandRequest)
        {
            if (id <= 0)
            {
                return BadRequest(new ApiResponse<object>
                {
                    IsSuccess = false,
                    Message = "Invalid Id"
                });
            }

            var brandInDb = await _unitOfWork.Brands.GetOneAsync(b => b.Id == id);
            if (brandInDb == null)
            {
                return NotFound(new ApiResponse<object>
                {
                    IsSuccess = false,
                    Message = "Brand not found"
                });
            }

            string? oldLogo = brandInDb.Logo;

            createUpdateBrandRequest.Adapt(brandInDb);
            brandInDb.Id = id;

            if (createUpdateBrandRequest.Logo != null && createUpdateBrandRequest.Logo.Length > 0)
            {
                string? newFileName = await SaveLogoAsync(createUpdateBrandRequest.Logo);
                brandInDb.Logo = newFileName;

                DeleteLogoFile(oldLogo);
            }
            else
            {
                brandInDb.Logo = oldLogo;
            }

            _unitOfWork.Brands.Update(brandInDb);
            await _unitOfWork.CommitAsync();

            return Ok(new ApiResponse<Brand>
            {
                IsSuccess = true,
                Message = "Brand updated successfully",
                Data = brandInDb
            });
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            if (id <= 0)
            {
                return BadRequest(new ApiResponse<object>
                {
                    IsSuccess = false,
                    Message = "Invalid Id"
                });
            }

            var brand = await _unitOfWork.Brands.GetOneAsync(b => b.Id == id);
            if (brand == null)
            {
                return NotFound(new ApiResponse<object>
                {
                    IsSuccess = false,
                    Message = "Brand not found"
                });
            }

            DeleteLogoFile(brand.Logo);

            _unitOfWork.Brands.Remove(brand);
            await _unitOfWork.CommitAsync();

            return NoContent();
        }

        private async Task<string?> SaveLogoAsync(IFormFile? logoFile)
        {
            if (logoFile == null || logoFile.Length == 0)
            {
                return null;
            }

            Directory.CreateDirectory(_imagesFolderPath);

            var fileName = $"{Guid.NewGuid()}-{Path.GetFileName(logoFile.FileName)}";
            var filePath = Path.Combine(_imagesFolderPath, fileName);

            await using var stream = new FileStream(filePath, FileMode.Create);
            await logoFile.CopyToAsync(stream);

            return fileName;
        }

        private void DeleteLogoFile(string? fileName)
        {
            if (string.IsNullOrWhiteSpace(fileName))
            {
                return;
            }

            var filePath = Path.Combine(_imagesFolderPath, fileName);
            if (global::System.IO.File.Exists(filePath))
            {
                global::System.IO.File.Delete(filePath);
            }
        }
    }
}