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
    public class CategoryController : ControllerBase
    {
        private readonly IUnitOfWork _unitOfWork;

        public CategoryController(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var categories = await _unitOfWork.Categories.GetAllAsync();
            return Ok(new ApiResponse<IEnumerable<Category>>
            {
                IsSuccess = true,
                Message = "Success",
                Data = categories
            });
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetOne(int id)
        {
            if (id <= 0)
            {
                return BadRequest(new ApiResponse<Category>
                {
                    IsSuccess = false,
                    Message = "Invalid Id",
                    Data = null
                });
            }
            var category = await _unitOfWork.Categories.GetOneAsync(c => c.Id == id);
            if (category == null)
            {
                return NotFound(new ApiResponse<Category>
                {
                    IsSuccess = false,
                    Message = "Category not found",
                    Data = null
                });
            }
            return Ok(new ApiResponse<Category>
            {
                IsSuccess = true,
                Message = "Success",
                Data = category
            });
        }


        [HttpPost]
        public async Task<IActionResult> Create(CreateUpdateCategoryRequest createUpdateCategoryRequest)

        {
            var category = createUpdateCategoryRequest.Adapt<Category>();
            await _unitOfWork.Categories.AddAsync(category);
            await _unitOfWork.CommitAsync();

            return CreatedAtAction(nameof(GetOne), new { id = category.Id }, new ApiResponse<Category>
            {
                IsSuccess = true,
                Message = "Category created successfully",
                Data = category
            });
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, CreateUpdateCategoryRequest createUpdateCategoryRequest)
        {
            if (id <= 0)
            {
                return BadRequest(new ApiResponse<object>
                {
                    IsSuccess = false,
                    Message = "Invalid Id"
                });
            }
            var category = await _unitOfWork.Categories.GetOneAsync(c => c.Id == id);
            category = createUpdateCategoryRequest.Adapt(category);
            if (category == null)
            {
                return NotFound(new ApiResponse<Category>
                {
                    IsSuccess = false,
                    Message = "Category not found",
                    Data = null
                });
            }

            _unitOfWork.Categories.Update(category);
            await _unitOfWork.CommitAsync();
            return Ok(new ApiResponse<object>
            {
                IsSuccess = true,
                Message = "Category updated successfully",

            });
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var category = await _unitOfWork.Categories.GetOneAsync(c => c.Id == id);
            if (category == null)
            {
                return NotFound(new ApiResponse<Category>
                {
                    IsSuccess = false,
                    Message = "Category not found",
                    Data = null
                });
            }

            _unitOfWork.Categories.Remove(category);
            await _unitOfWork.CommitAsync();
            return NoContent();
        }


    }
}
