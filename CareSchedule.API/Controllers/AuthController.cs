using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using CareSchedule.API.Contracts;
using CareSchedule.API.Extensions;
using CareSchedule.Services.Interface;
using CareSchedule.DTOs;

namespace CareSchedule.API.Controllers
{
    [ApiController]
    [Route("auth")]
    public class AuthController(IAuthService _authService) : ControllerBase
    {
        [AllowAnonymous]
        [HttpPost("login")]
        public ActionResult<ApiResponse<LoginResponseDto>> Login([FromBody] LoginRequestDto dto)
        {
            var result = _authService.Login(dto.Email, dto.Role, dto.SiteId);
            return ApiResponse<LoginResponseDto>.Ok(result, "Login successful.");
        }

        [Authorize]
        [HttpPost("logout")]
        public ActionResult<ApiResponse<object>> Logout()
        {
            var userId = User.GetUserId();
            _authService.Logout(userId);
            return ApiResponse<object>.Ok(null, "Logout successful.");
        }

        [AllowAnonymous]
        [HttpGet("sites")]
        public ActionResult<ApiResponse<List<AuthSiteDto>>> GetSites()
        {
            var sites = _authService.GetActiveSites();
            return ApiResponse<List<AuthSiteDto>>.Ok(sites, "Active sites retrieved.");
        }

        [Authorize]
        [HttpPost("switch-site")]
        public ActionResult<ApiResponse<SwitchSiteResponseDto>> SwitchSite([FromBody] SwitchSiteRequestDto dto)
        {
            var userId = User.GetUserId();
            var result = _authService.SwitchSite(userId, dto.SiteId);
            return ApiResponse<SwitchSiteResponseDto>.Ok(result, "Site switched successfully.");
        }
    }
}
