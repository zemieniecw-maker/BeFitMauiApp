namespace BeFit.Api.Auth;

public class JwtOptions
{
    public string Issuer { get; set; } = "BeFit";
    public string Audience { get; set; } = "BeFitMobile";
    public string Key { get; set; } = "CHANGE_ME_TO_A_LONG_RANDOM_SECRET_32+_CHARS";
    public int ExpMinutes { get; set; } = 240;
}
