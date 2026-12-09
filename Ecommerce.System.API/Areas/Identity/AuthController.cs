using Ecommerce.System.API.DBSeeding;
using Ecommerce.System.API.DTOs.Request;
using Ecommerce.System.API.DTOs.Response;
using Ecommerce.System.API.Reposetories;
using Microsoft.AspNetCore.Mvc;

namespace Ecommerce.System.API.Areas.Identity
{
    [Area("Identity")]
    [Route("api/[area]/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly SignInManager<ApplicationUser> _signInManager;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IEmailSender _emailSender;

        public AuthController(
            UserManager<ApplicationUser> userManager,
            SignInManager<ApplicationUser> signInManager,
            IUnitOfWork unitOfWork,
            IEmailSender emailSender)
        {
            _userManager = userManager;
            _signInManager = signInManager;
            _unitOfWork = unitOfWork;
            _emailSender = emailSender;
        }

        [HttpPost]
        public async Task<IActionResult> Register(RegisterRequest registerRequest)
        {

            ApplicationUser user = new ApplicationUser()
            {
                Name = registerRequest.Name,
                Address = registerRequest.Address,
                UserName = registerRequest.UserName,
                Email = registerRequest.Email
            };
            var result = await _userManager.CreateAsync(user, registerRequest.Password);
            if (!result.Succeeded)
            {
                return BadRequest(new ApiResponse<object>()
                {
                    IsSuccess = false,
                    Message = "User registration failed.",
                    Errors = result.Errors.Select(e => e.Description)
                });
            }
            var token = await _userManager.GenerateEmailConfirmationTokenAsync(user);
            var Link = Url.Action("ConfirmEmail", "Account", new { area = "Identity", id = user.Id, token }, Request.Scheme);

            await _emailSender.SendEmailAsync(
                registerRequest.Email,
                "Confirm your email ",
                $"<h1>Welcome to Ecommerce!</h1><p>Please confirm your email address by clicking <a href='{Link}'>here</a>.</p>");
            await _userManager.AddToRoleAsync(user, CD.CUSTOMER);

            return CreatedAtAction("Login", new ApiResponse<object>()
            {
                IsSuccess = true,
                Message = "User registered successfully."
            });
        }


    }
}
