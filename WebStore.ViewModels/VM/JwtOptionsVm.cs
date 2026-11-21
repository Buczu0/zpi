namespace WebStore.ViewModels.VM;

public sealed class JwtOptionsVm
{
    public string Issuer { get; set; } = "";
    public string Audience { get; set; } = "";
    public string SecretKey { get; set; } = "";
    public int TokenExpirationMinutes { get; set; } = 20;
}
