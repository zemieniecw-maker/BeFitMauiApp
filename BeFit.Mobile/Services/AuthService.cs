using BeFit.Mobile.Models;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;

namespace BeFit.Mobile.Services;

public class AuthService
{
    private const string TokenKey = "befit_token";
    private const string ExpKey = "befit_exp";

    public string? Token { get; private set; }
    public DateTime? ExpiresAtUtc { get; private set; }
    public bool IsAuthenticated => !string.IsNullOrWhiteSpace(Token) && ExpiresAtUtc > DateTime.UtcNow;
    public bool IsAdmin { get; private set; }

    public event Action? AuthChanged;

    public async Task LoadAsync()
    {
        Token = await SecureStorage.Default.GetAsync(TokenKey);
        var expStr = await SecureStorage.Default.GetAsync(ExpKey);
        ExpiresAtUtc = DateTime.TryParse(expStr, out var dt) ? dt : null;

        ComputeIsAdmin();
        AuthChanged?.Invoke();
    }

    public async Task SaveAsync(AuthResult result)
    {
        Token = result.Token;
        ExpiresAtUtc = result.ExpiresAtUtc;

        await SecureStorage.Default.SetAsync(TokenKey, Token);
        await SecureStorage.Default.SetAsync(ExpKey, ExpiresAtUtc.Value.ToString("O"));

        ComputeIsAdmin();
        AuthChanged?.Invoke();
    }

    public async Task LogoutAsync()
    {
        Token = null;
        ExpiresAtUtc = null;
        IsAdmin = false;

        SecureStorage.Default.Remove(TokenKey);
        SecureStorage.Default.Remove(ExpKey);

        AuthChanged?.Invoke();
    }

    private void ComputeIsAdmin()
    {
        IsAdmin = false;
        if (string.IsNullOrWhiteSpace(Token)) return;

        var handler = new JwtSecurityTokenHandler();
        var jwt = handler.ReadJwtToken(Token);

        // Role może być ClaimTypes.Role albo "role"
        var roles = jwt.Claims
            .Where(c => c.Type == ClaimTypes.Role || c.Type == "role")
            .Select(c => c.Value);

        IsAdmin = roles.Any(r => string.Equals(r, "Admin", StringComparison.OrdinalIgnoreCase));
    }
}
