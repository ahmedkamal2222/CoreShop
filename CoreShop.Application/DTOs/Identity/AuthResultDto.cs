namespace CoreShop.Application.DTOs.Identity
{
    public class AuthResultDto
    {
        public bool Succeeded { get; set; }
        public string? Email { get; set; }
        public string? DisplayName { get; set; }
        public string? AccessToken { get; set; }
        public DateTime? AccessTokenExpiresAt { get; set; }
        public string? RefreshToken { get; set; }
        public string? Error { get; set; }

        public static AuthResultDto Fail(string error) => new() { Succeeded = false, Error = error };
    }
}
