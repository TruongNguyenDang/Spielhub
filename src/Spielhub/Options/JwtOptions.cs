namespace Spielhub.Options
{
    public class JwtOptions
    {
        public string Secret { get; set; } = string.Empty;
        public string Issuer { get; set; } = string.Empty;
        public int ExpiresInMinutes { get; set; }
    }
}