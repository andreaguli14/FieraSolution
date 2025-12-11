using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Microsoft.IdentityModel.Tokens;
using Fiera.Application.DTOs;
using Fiera.Application.Interfaces;
using Fiera.Domain.Entities;

namespace Fiera.Application.Services;

public class AuthService : IAuthService
{
  private readonly UserManager<ApplicationUser> _userManager;
  private readonly SignInManager<ApplicationUser> _signInManager;
  private readonly IConfiguration _configuration;
  private readonly ILogger<AuthService> _logger;

  public AuthService(
      UserManager<ApplicationUser> userManager,
      SignInManager<ApplicationUser> signInManager,
      IConfiguration configuration,
      ILogger<AuthService> logger
    )
  {
    _userManager = userManager;
    _signInManager = signInManager;
    _configuration = configuration;
    _logger = logger;
  }

  public async Task<ApiResponse<LoginResponseDto>> LoginAsync(LoginDto dto)
  {
    try
    {
      var user = await _userManager.FindByEmailAsync(dto.Email);

      if (user == null)
      {
        return new ApiResponse<LoginResponseDto>
        {
          Success = false,
          Message = "Email o password non corretti"
        };
      }

      if (!user.IsActive)
      {
        return new ApiResponse<LoginResponseDto>
        {
          Success = false,
          Message = "Account disabilitato. Contatta l'amministratore."
        };
      }

      var result = await _signInManager.CheckPasswordSignInAsync(user, dto.Password, true);

      if (!result.Succeeded)
      {
        return new ApiResponse<LoginResponseDto>
        {
          Success = false,
          Message = "Email o password non corretti"
        };
      }

      var token = await GenerateJwtToken(user);

      user.LastLoginAt = DateTime.UtcNow;
      await _userManager.UpdateAsync(user);

      var roles = await _userManager.GetRolesAsync(user);

      _logger.LogInformation("User {Email} logged in successfully", user.Email);

      return new ApiResponse<LoginResponseDto>
      {
        Success = true,
        Data = new LoginResponseDto
        {
          Token = token,
          ExpiresAt = DateTime.UtcNow.AddMinutes(
                  int.Parse(_configuration["JwtSettings:ExpirationMinutes"]!)),
          User = new UserDto
          {
            Id = user.Id,
            Email = user.Email!,
            FirstName = user.FirstName,
            LastName = user.LastName,
            Role = roles.FirstOrDefault() ?? "User"
          }
        },
        Message = "Login effettuato con successo"
      };
    }
    catch (Exception ex)
    {
      _logger.LogError(ex, "Error during login for {Email}", dto.Email);
      return new ApiResponse<LoginResponseDto>
      {
        Success = false,
        Message = "Errore durante il login"
      };
    }
  }

  public async Task<ApiResponse<UserDto>> RegisterAsync(RegisterDto dto)
  {
    try
    {
      var existingUser = await _userManager.FindByEmailAsync(dto.Email);
      if (existingUser != null)
      {
        return new ApiResponse<UserDto>
        {
          Success = false,
          Message = "Email già registrata"
        };
      }

      var user = new ApplicationUser
      {
        UserName = dto.Email,
        Email = dto.Email,
        FirstName = dto.FirstName,
        LastName = dto.LastName,
        IsActive = true
      };

      var result = await _userManager.CreateAsync(user, dto.Password);

      if (!result.Succeeded)
      {
        return new ApiResponse<UserDto>
        {
          Success = false,
          Message = "Errore durante la registrazione",
          Errors = result.Errors.Select(e => e.Description).ToList()
        };
      }

      if (!string.IsNullOrEmpty(dto.Role))
      {
        await _userManager.AddToRoleAsync(user, dto.Role);
      }

      _logger.LogInformation("New user registered: {Email} with role {Role}",
          user.Email, dto.Role);

      return new ApiResponse<UserDto>
      {
        Success = true,
        Data = new UserDto
        {
          Id = user.Id,
          Email = user.Email!,
          FirstName = user.FirstName,
          LastName = user.LastName,
          Role = dto.Role
        },
        Message = "Registrazione completata con successo"
      };
    }
    catch (Exception ex)
    {
      _logger.LogError(ex, "Error during registration for {Email}", dto.Email);
      return new ApiResponse<UserDto>
      {
        Success = false,
        Message = "Errore durante la registrazione"
      };
    }
  }

  public async Task<ApiResponse<bool>> ForgotPasswordAsync(ForgotPasswordDto dto)
  {
    try
    {
      var user = await _userManager.FindByEmailAsync(dto.Email);

      if (user == null)
      {
        return new ApiResponse<bool>
        {
          Success = false,
          Message = "Utente non trovato"
        };
      }

      var token = await _userManager.GeneratePasswordResetTokenAsync(user);
      _logger.LogInformation("Password reset requested for {Email}", dto.Email);

      return new ApiResponse<bool>
      {
        Success = true,
        Data = true,
        Message = $"Token di recupero password : {token}"
      };
    }
    catch (Exception ex)
    {
      _logger.LogError(ex, "Error during password reset request for {Email}", dto.Email);
      return new ApiResponse<bool>
      {
        Success = false,
        Message = "Errore durante la richiesta di reset password"
      };
    }
  }

  public async Task<ApiResponse<bool>> ResetPasswordAsync(ResetPasswordDto dto)
  {
    try
    {
      var user = await _userManager.FindByEmailAsync(dto.Email);

      if (user == null)
      {
        return new ApiResponse<bool>
        {
          Success = false,
          Message = "Utente non trovato"
        };
      }

      var result = await _userManager.ResetPasswordAsync(user, dto.Token, dto.NewPassword);

      if (!result.Succeeded)
      {
        return new ApiResponse<bool>
        {
          Success = false,
          Message = "Errore durante il reset della password",
          Errors = result.Errors.Select(e => e.Description).ToList()
        };
      }

      _logger.LogInformation("Password reset successful for {Email}", dto.Email);

      return new ApiResponse<bool>
      {
        Success = true,
        Data = true,
        Message = "Password reimpostata con successo"
      };
    }
    catch (Exception ex)
    {
      _logger.LogError(ex, "Error during password reset for {Email}", dto.Email);
      return new ApiResponse<bool>
      {
        Success = false,
        Message = "Errore durante il reset della password"
      };
    }
  }

  private async Task<string> GenerateJwtToken(ApplicationUser user)
  {
    var roles = await _userManager.GetRolesAsync(user);

    var claims = new List<Claim>
        {
            new Claim(JwtRegisteredClaimNames.Sub, user.Id),
            new Claim(JwtRegisteredClaimNames.Email, user.Email!),
            new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
            new Claim(ClaimTypes.NameIdentifier, user.Id),
            new Claim(ClaimTypes.Name, user.Email!),
            new Claim("firstName", user.FirstName),
            new Claim("lastName", user.LastName)
        };

    foreach (var role in roles)
    {
      claims.Add(new Claim(ClaimTypes.Role, role));
    }

    var jwtSettings = _configuration.GetSection("JwtSettings");
    var secretKey = new SymmetricSecurityKey(
        Encoding.UTF8.GetBytes(jwtSettings["SecretKey"]!));

    var credentials = new SigningCredentials(secretKey, SecurityAlgorithms.HmacSha256);

    var token = new JwtSecurityToken(
        issuer: jwtSettings["Issuer"],
        audience: jwtSettings["Audience"],
        claims: claims,
        expires: DateTime.UtcNow.AddMinutes(
            int.Parse(jwtSettings["ExpirationMinutes"]!)),
        signingCredentials: credentials
    );

    return new JwtSecurityTokenHandler().WriteToken(token);
  }
}