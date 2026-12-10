using FluentValidation;
using Microsoft.AspNetCore.Mvc;
using WarrantyCare.Application.Accounts;
using WarrantyCare.Application.Products;
using WarrantyCare.WebApi.Security;
using WarrantyCare.WebApi.Models.Products;

namespace WarrantyCare.WebApi.Controllers;

[ApiController]
[Route("api/auth")]
public sealed class AuthController(AccountService accounts, TokenService tokens, IValidator<RegisterCustomerRequest> registerValidator, IValidator<LoginRequest> loginValidator, IValidator<BootstrapAdminRequest> bootstrapValidator) : ControllerBase
{
    [HttpPost("bootstrapAdmin")]
    public async Task<IActionResult> BootstrapAdmin(BootstrapAdminRequest request)
    {
        var validation = await bootstrapValidator.ValidateAsync(request);
        if (!validation.IsValid) return BadRequest(new ApiResponse<object>(400, string.Join(" ", validation.Errors.Select(x => x.ErrorMessage)), null));
        var result = await accounts.BootstrapAdminAsync(request);
        if (result.Data is null) return StatusCode(result.StatusCode, new ApiResponse<AccountDto>(result.StatusCode, result.Message, null));
        var data = new LoginDto(result.Data, tokens.Create(result.Data));
        return StatusCode(result.StatusCode, new ApiResponse<LoginDto>(result.StatusCode, result.Message, data));
    }

    [HttpPost("registerCustomer")]
    public async Task<IActionResult> RegisterCustomer(RegisterCustomerRequest request)
    {
        var validation = await registerValidator.ValidateAsync(request);
        if (!validation.IsValid) return BadRequest(new ApiResponse<object>(400, string.Join(" ", validation.Errors.Select(x => x.ErrorMessage)), null));
        var result = await accounts.RegisterCustomerAsync(request);
        return StatusCode(result.StatusCode, new ApiResponse<AccountDto>(result.StatusCode, result.Message, result.Data));
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login(LoginRequest request)
    {
        var validation = await loginValidator.ValidateAsync(request);
        if (!validation.IsValid) return BadRequest(new ApiResponse<object>(400, string.Join(" ", validation.Errors.Select(x => x.ErrorMessage)), null));
        var (result, hash) = await accounts.GetForLoginAsync(request.Email);
        if (result.Data is null || hash is null || !accounts.VerifyPassword(request.Password, hash))
            return Unauthorized(new ApiResponse<object>(401, "Email or password is incorrect.", null));
        var data = new LoginDto(result.Data, tokens.Create(result.Data));
        return Ok(new ApiResponse<LoginDto>(200, "Signed in.", data));
    }
}
