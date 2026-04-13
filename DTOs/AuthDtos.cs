namespace CareSchedule.DTOs
{
    public class LoginRequestDto
    {
        public string Email { get; set; } = string.Empty;
        public string Role { get; set; } = string.Empty;
        public int? SiteId { get; set; }
    }

    public class LoginResponseDto
    {
        public int UserId { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Role { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Status { get; set; } = "Active";
        public int? ProviderId { get; set; }
        public int? SiteId { get; set; }
        public string? SiteName { get; set; }
        public string Token { get; set; } = string.Empty;
    }

    public class LogoutRequestDto
    {
        public int UserId { get; set; }
    }

    public class SwitchSiteRequestDto
    {
        public int SiteId { get; set; }
    }

    public class SwitchSiteResponseDto
    {
        public int? SiteId { get; set; }
        public string? SiteName { get; set; }
        public string Token { get; set; } = string.Empty;
    }

    public class AuthSiteDto
    {
        public int SiteId { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Timezone { get; set; } = string.Empty;
    }
}