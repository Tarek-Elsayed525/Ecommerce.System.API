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

        [HttpPost("Register")]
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
            var Link = Url.Action("ConfirmEmail", "Auth", new { area = "Identity", id = user.Id, token }, Request.Scheme);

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


        [HttpPost("Login")]
        public async Task<IActionResult> Login(LoginRequest loginRequest)
        {

            var user = await _userManager.FindByNameAsync(loginRequest.UserNameorEmail) ?? await _userManager.FindByEmailAsync(loginRequest.UserNameorEmail);
            if (user == null)
            {

                return NotFound(new ApiResponse<object>()
                {
                    IsSuccess = false,
                    Message = "User Not Found."
                });
            }
            var result = await _signInManager.PasswordSignInAsync(user, loginRequest.Password, loginRequest.RememberMe, true);
            if (!result.Succeeded)
            {
                List<string> errors = new List<string>();
                if (result.IsLockedOut)
                {

                    errors.Add("User account is locked out.");

                }
                else if (result.IsNotAllowed)
                {
                    errors.Add("Please confirm your email address first.");

                }
                else
                {
                    errors.Add("Invalid login attempt.");

                }
                return BadRequest(new ApiResponse<object>()
                {
                    IsSuccess = false,
                    Message = "Invalid login attempt.",
                    Errors = errors
                });
            }


            return Ok(new ApiResponse<object>()
            {
                IsSuccess = true,
                Message = "Login successful."
            });
        }



        [HttpGet("ConfirmEmail")]
        public async Task<IActionResult> ConfirmEmail(string id, string token)
        {
            var user = await _userManager.FindByIdAsync(id);
            var result = await _userManager.ConfirmEmailAsync(user, token);
            if (!result.Succeeded)
            {

                return BadRequest(new ApiResponse<object>()
                {
                    IsSuccess = false,
                    Message = "Failed to confirm email."
                });
            }

            return Ok(new ApiResponse<object>()
            {
                IsSuccess = true,
                Message = "Email confirmed successfully."
            });
        }



        [HttpPost("ResendEmailConfirmation")]
        public async Task<IActionResult> ResendEmailConfirmation(ResendEmailConfirmationRequest resendEmailConfirmationRequest)
        {

            var user = await _userManager.FindByNameAsync(resendEmailConfirmationRequest.UserNameOrEmail) ?? await _userManager.FindByEmailAsync(resendEmailConfirmationRequest.UserNameOrEmail);
            if (user == null)
            {

                return NotFound(new ApiResponse<object>()
                {
                    IsSuccess = false,
                    Message = "User not found."
                });
            }
            if (user.EmailConfirmed)
            {
                return BadRequest(new ApiResponse<object>()
                {
                    IsSuccess = false,
                    Message = "Email is already confirmed."
                });
            }

            var token = await _userManager.GenerateEmailConfirmationTokenAsync(user);
            var Link = Url.Action("ConfirmEmail", "Auth", new { area = "Identity", id = user.Id, token }, Request.Scheme);

            await _emailSender.SendEmailAsync(
                user.Email,
                "Confirm your email ",
                $"<h1>Welcome </h1><p>Please confirm your email address by clicking <a href='{Link}'>here</a>.</p>");

            return Ok(new ApiResponse<object>()
            {
                IsSuccess = true,
                Message = "Confirmation email has been sent successfully. Please check your inbox."
            });
        }

        [HttpPost("ForgetPassword")]
        public async Task<IActionResult> ForgetPassword(ForgetPasswordRequest forgetPasswordRequest)
        {

            var user = await _userManager.FindByNameAsync(forgetPasswordRequest.UserNameOrEmail) ?? await _userManager.FindByEmailAsync(forgetPasswordRequest.UserNameOrEmail);
            if (user == null)
            {

                return NotFound(new ApiResponse<object>()
                {
                    IsSuccess = false,
                    Message = "User not found."
                });
            }

            var OTP = new Random().Next(1000, 9999).ToString();

            var applicationUserOTP = new ApplicationUserOTP(user.Id, OTP);

            await _unitOfWork.ApplicationUserOTPs.AddAsync(applicationUserOTP);
            await _unitOfWork.CommitAsync();

            await _emailSender.SendEmailAsync(
                user.Email,
                "Reset your password",
                $"<h1>use this {OTP} to Reset Password</h1>");
            return Ok(new ApiResponse<string>()
            {
                IsSuccess = true,
                Message = "OTP has been sent to your email successfully.",
                Data = user.Id
            });
        }

        [HttpPost("VerifyOTP")]
        public async Task<IActionResult> VerifyOTP(VerifyOTPRequest verifyOTPRequest)
        {


            var user = await _userManager.FindByIdAsync(verifyOTPRequest.UserId);
            if (user == null)
            {

                return NotFound(new ApiResponse<object>()
                {
                    IsSuccess = false,
                    Message = "User not found."
                });
            }

            var applicationUserOTP = await _unitOfWork.ApplicationUserOTPs.GetAllAsync(a =>
            a.ApplicationUserId == verifyOTPRequest.UserId
            && a.IsValid
            && a.ValidTo >= DateTime.UtcNow

            );
            var otp = applicationUserOTP.OrderBy(a => a.CreatedAt).LastOrDefault();
            if (otp == null || otp.OTP != verifyOTPRequest.OTPCode)
            {

                return BadRequest(new ApiResponse<object>()
                {
                    IsSuccess = false,
                    Message = "Invalid OTP.",

                });
            }
            otp.IsValid = false;
            await _unitOfWork.CommitAsync();
            var token = await _userManager.GeneratePasswordResetTokenAsync(user);

            return Ok(new ApiResponse<object>()
            {
                IsSuccess = true,
                Message = "OTP verified successfully.",
                Data = new { userId = verifyOTPRequest.UserId, token }
            });
        }

        [HttpPost("ResetPassword")]
        public async Task<IActionResult> ResetPassword(ResetPasswordRequest resetPasswordRequest)
        {

            var user = await _userManager.FindByIdAsync(resetPasswordRequest.UserId);
            if (user == null)
            {

                return NotFound(new ApiResponse<object>()
                {
                    IsSuccess = false,
                    Message = "User not found."
                });
            }
            var result = await _userManager.ResetPasswordAsync(user, resetPasswordRequest.Token, resetPasswordRequest.NewPassword);
            if (!result.Succeeded)
            {

                return BadRequest(new ApiResponse<object>()
                {
                    IsSuccess = false,
                    Message = "Failed to reset password.",
                    Errors = result.Errors.Select(e => e.Description)
                });
            }

            return Ok(new ApiResponse<object>()
            {
                IsSuccess = true,
                Message = "Password reset successfully."
            });
        }


    }
}
