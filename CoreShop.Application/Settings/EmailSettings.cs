namespace CoreShop.Application.Settings
{
    public class EmailSettings
    {
        public string Host { get; set; } = string.Empty;
        public int Port { get; set; } = 587;
        public string Username { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
        public string FromAddress { get; set; } = string.Empty;
        public string FromName { get; set; } = "CoreShop";
        public bool UseSsl { get; set; } = true;

        // Base URL used to build confirmation / reset links (your frontend or API).
        public string ClientAppBaseUrl { get; set; } = string.Empty;
    }
}
