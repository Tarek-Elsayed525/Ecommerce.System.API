using Ecommerce.System.API.DTOs.Request;
using Ecommerce.System.API.DTOs.Response;
using Mapster;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Ecommerce.System.API.Areas.Identity
{
    [Area("Identity")]
    [Route("api/[area]/[controller]")]
    [ApiController]
    [Authorize]
    public class ProfileController : ControllerBase
    {
        readonly private UserManager<ApplicationUser> _userManager;
        private readonly SignInManager<ApplicationUser> _signInManager;

        public ProfileController(UserManager<ApplicationUser> userManager, SignInManager<ApplicationUser> signInManager)
        {
            _userManager = userManager;
            _signInManager = signInManager;
        }


        [HttpGet("GetDetails")]
        public async Task<IActionResult> GetDetails()
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null)
            {
                return NotFound(new ApiResponse<object>()
                {
                    IsSuccess = false,
                    Message = "User Not Found."
                });
            }

            var UserResponse = user.Adapt<ProfileResponse>();

            return Ok(new ApiResponse<ProfileResponse>()
            {
                IsSuccess = true,
                Message = "User details retrieved successfully.",
                Data = UserResponse
            });
        }


        [HttpPut("UpdateProfile")]
        public async Task<IActionResult> UpdateProfile(ProfileRequest profileRequest)
        {

            var user = await _userManager.GetUserAsync(User);

            user.Name = profileRequest.Name;
            user.Address = profileRequest.Address;
            user.PhoneNumber = profileRequest.PhoneNumber;

            var result = await _userManager.UpdateAsync(user);
            if (!result.Succeeded)
            {

                return BadRequest(new ApiResponse<object>()
                {
                    IsSuccess = false,
                    Message = "Failed to update profile.",
                    Errors = result.Errors.Select(e => e.Description)
                });
            }
            return Ok(new ApiResponse<object>()
            {
                IsSuccess = true,
                Message = "Profile updated successfully."
            });
        }

        [HttpPut("UpdatePassword")]
        public async Task<IActionResult> UpdatePassword(ChangePasswordRequest changePasswordRequest)
        {

            if (changePasswordRequest.NewPassword != changePasswordRequest.ConfirmPassword)
            {
                return BadRequest(new ApiResponse<object>()
                {
                    IsSuccess = false,
                    Message = "New password and confirm password do not match."
                });
            }
            var user = await _userManager.GetUserAsync(User);
            var result = await _userManager.ChangePasswordAsync(user, changePasswordRequest.CurrentPassword, changePasswordRequest.ConfirmPassword);
            if (!result.Succeeded)
            {

                return BadRequest(new ApiResponse<object>()
                {
                    IsSuccess = false,
                    Message = "Failed to change password.",
                    Errors = result.Errors.Select(e => e.Description)
                });

            }
            await _signInManager.RefreshSignInAsync(user);

            return Ok(new ApiResponse<object>()
            {
                IsSuccess = true,
                Message = "Password changed successfully."
            });
        }





    }
}
