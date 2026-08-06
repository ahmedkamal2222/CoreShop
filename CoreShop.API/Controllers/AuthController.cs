using CoreShop.API.Errors;
using CoreShop.Application.DTOs.Identity;
using CoreShop.Application.Interfaces.Identity;
using FluentValidation;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CoreShop.API.Controllers
{
    public class AuthController : BaseApiController
    {
        private readonly IIdentityService _identityService;
        private readonly IValidator<RegisterDto> _registerValidator;
        private readonly IValidator<LoginDto> _loginValidator;
        private readonly IValidator<ForgotPasswordDto> _forgotPasswordValidator;
        private readonly IValidator<ResetPasswordDto> _resetPasswordValidator;

        public AuthController(
            IIdentityService identityService,
            IValidator<RegisterDto> registerValidator,
            IValidator<LoginDto> loginValidator,
            IValidator<ForgotPasswordDto> forgotPasswordValidator,
            IValidator<ResetPasswordDto> resetPasswordValidator)
        {
            _identityService = identityService;
            _registerValidator = registerValidator;
            _loginValidator = loginValidator;
            _forgotPasswordValidator = forgotPasswordValidator;
            _resetPasswordValidator = resetPasswordValidator;
        }

        private string ClientIp => HttpContext.Connection.RemoteIpAddress?.ToString() ?? "unknown";

        [HttpPost("register")]
        public async Task<ActionResult<AuthResultDto>> Register(RegisterDto dto)
        {
            var validation = await _registerValidator.ValidateAsync(dto);
            if (!validation.IsValid)
                return BadRequest(new ApiValidationErrorResponse { Errors = validation.Errors.Select(e => e.ErrorMessage).ToArray() });

            var result = await _identityService.RegisterAsync(dto, ClientIp);
            if (!result.Succeeded)
                return BadRequest(new ApiResponse(400, result.Error));

            return Ok(result);
        }

        [HttpPost("login")]
        public async Task<ActionResult<AuthResultDto>> Login(LoginDto dto)
        {
            var validation = await _loginValidator.ValidateAsync(dto);
            if (!validation.IsValid)
                return BadRequest(new ApiValidationErrorResponse { Errors = validation.Errors.Select(e => e.ErrorMessage).ToArray() });

            var result = await _identityService.LoginAsync(dto, ClientIp);
            if (!result.Succeeded)
                return Unauthorized(new ApiResponse(401, result.Error));

            return Ok(result);
        }

        [HttpPost("refresh-token")]
        public async Task<ActionResult<AuthResultDto>> RefreshToken(RefreshTokenRequestDto dto)
        {
            var result = await _identityService.RefreshTokenAsync(dto.RefreshToken, ClientIp);
            if (!result.Succeeded)
                return Unauthorized(new ApiResponse(401, result.Error));

            return Ok(result);
        }

        [HttpPost("revoke-token")]
        [Authorize]
        public async Task<IActionResult> RevokeToken(RefreshTokenRequestDto dto)
        {
            var revoked = await _identityService.RevokeRefreshTokenAsync(dto.RefreshToken, ClientIp);
            if (!revoked)
                return BadRequest(new ApiResponse(400, "Token could not be revoked."));

            return NoContent();
        }

        [HttpGet("confirm-email")]
        public async Task<IActionResult> ConfirmEmail([FromQuery] Guid userId, [FromQuery] string token)
        {
            var confirmed = await _identityService.ConfirmEmailAsync(userId, token);
            if (!confirmed)
                return BadRequest(new ApiResponse(400, "Email confirmation failed."));

            return Ok(new ApiResponse(200, "Email confirmed successfully."));
        }

        [HttpPost("forgot-password")]
        public async Task<IActionResult> ForgotPassword(ForgotPasswordDto dto)
        {
            var validation = await _forgotPasswordValidator.ValidateAsync(dto);
            if (!validation.IsValid)
                return BadRequest(new ApiValidationErrorResponse { Errors = validation.Errors.Select(e => e.ErrorMessage).ToArray() });

            await _identityService.ForgotPasswordAsync(dto.Email);

            // Always return 200 regardless of whether the email exists, to avoid account enumeration.
            return Ok(new ApiResponse(200, "If that email is registered, a reset link has been sent."));
        }

        [HttpPost("reset-password")]
        public async Task<IActionResult> ResetPassword(ResetPasswordDto dto)
        {
            var validation = await _resetPasswordValidator.ValidateAsync(dto);
            if (!validation.IsValid)
                return BadRequest(new ApiValidationErrorResponse { Errors = validation.Errors.Select(e => e.ErrorMessage).ToArray() });

            var reset = await _identityService.ResetPasswordAsync(dto);
            if (!reset)
                return BadRequest(new ApiResponse(400, "Password reset failed. The link may be invalid or expired."));

            return Ok(new ApiResponse(200, "Password has been reset successfully."));
        }
    }
}
