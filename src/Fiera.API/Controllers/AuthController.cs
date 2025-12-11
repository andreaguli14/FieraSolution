using Emgu.CV.Features2D;
using Fiera.Application.DTOs;
using Fiera.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Fiera.API.Controllers
{
  [ApiController]
  [Route("api/[controller]")]
  public class AuthController : ControllerBase
  {
    private readonly IAuthService _authService;
    private readonly ILogger<AuthController> _logger;

    public AuthController(IAuthService authService, ILogger<AuthController> logger)
    {
      _authService = authService;
      _logger = logger;
    }

    /// <summary>
    /// Login utente
    /// </summary>
    [HttpPost("login")]
    public async Task<ActionResult<ApiResponse<LoginResponseDto>>> Login([FromBody] LoginDto dto)
    {
      var result = await _authService.LoginAsync(dto);

      if (!result.Success)
      {
        return BadRequest(result);
      }

      return Ok(result);
    }

    /// <summary>
    /// Registrazione nuovo utente (Admin/Supervisor)
    /// </summary>
    [HttpPost("register")]
    public async Task<ActionResult<ApiResponse<UserDto>>> Register([FromBody] RegisterDto dto)
    {
      var result = await _authService.RegisterAsync(dto);

      if (!result.Success)
      {
        return BadRequest(result);
      }

      return CreatedAtAction(nameof(Register), result);
    }

    /// <summary>
    /// Richiesta reset password
    /// </summary>
    [HttpPost("forgot-password")]
    public async Task<ActionResult<ApiResponse<bool>>> ForgotPassword([FromBody] ForgotPasswordDto dto)
    {
      var result = await _authService.ForgotPasswordAsync(dto);
      return Ok(result);
    }

    /// <summary>
    /// Reset password con token
    /// </summary>
    [HttpPost("reset-password")]
    public async Task<ActionResult<ApiResponse<bool>>> ResetPassword([FromBody] ResetPasswordDto dto)
    {
      var result = await _authService.ResetPasswordAsync(dto);

      if (!result.Success)
      {
        return BadRequest(result);
      }

      return Ok(result);
    }

  }
}
