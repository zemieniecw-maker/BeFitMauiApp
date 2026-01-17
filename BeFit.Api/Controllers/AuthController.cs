using BeFit.Api.Auth;
using BeFit.Api.Data;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace BeFit.Api.Controllers;

[ApiController]
[Route("api/auth")]
public class AuthController : ControllerBase
{
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly SignInManager<ApplicationUser> _signIn;
    private readonly JwtTokenService _jwt;

    public AuthController(UserManager<ApplicationUser> userManager, SignInManager<ApplicationUser> signIn, JwtTokenService jwt)
    {
        _userManager = userManager;
        _signIn = signIn;
        _jwt = jwt;
    }

    [HttpPost("register")]
    public async Task<IActionResult> Register(RegisterDto dto)
    {
        var user = new ApplicationUser { UserName = dto.Email, Email = dto.Email };
        var res = await _userManager.CreateAsync(user, dto.Password);

        if (!res.Succeeded)
            return BadRequest(res.Errors.Select(e => e.Description));

        // Domyślnie użytkownik bez roli admin
        return Ok();
    }

    [HttpPost("login")]
    public async Task<ActionResult<AuthResult>> Login(LoginDto dto)
    {
        var user = await _userManager.FindByEmailAsync(dto.Email);
        if (user is null) return Unauthorized();

        var ok = await _signIn.CheckPasswordSignInAsync(user, dto.Password, lockoutOnFailure: true);
        if (!ok.Succeeded) return Unauthorized();

        var token = await _jwt.CreateTokenAsync(user);
        return Ok(token);
    }
}

