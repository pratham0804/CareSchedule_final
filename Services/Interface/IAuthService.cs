using CareSchedule.DTOs;

namespace CareSchedule.Services.Interface
{
    public interface IAuthService
    {
        LoginResponseDto Login(string email, string role, int? siteId);
        void Logout(int userId);
        SwitchSiteResponseDto SwitchSite(int userId, int siteId);
        List<AuthSiteDto> GetActiveSites();
    }
}