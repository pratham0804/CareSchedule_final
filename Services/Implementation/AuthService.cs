using System;
using System.Collections.Generic;
using CareSchedule.Services.Interface;
using CareSchedule.DTOs;
using CareSchedule.Infrastructure;
using CareSchedule.Repositories.Interface;

namespace CareSchedule.Services.Implementation
{
    public class AuthService(
        IUserRepository _userRepo,
        ISiteRepository _siteRepo,
        IAuditLogService _auditService,
        IJwtTokenService _jwtTokenService) : IAuthService
    {
        private static readonly string[] AllowedRoles =
        [
            "Patient", "FrontDesk", "Provider", "Nurse", "Tech", "Operations", "Admin"
        ];

        public LoginResponseDto Login(string email, string role, int? siteId)
        {
            if (string.IsNullOrWhiteSpace(email))
                throw new ArgumentException("Email is required.");
            if (string.IsNullOrWhiteSpace(role))
                throw new ArgumentException("Role is required.");

            var normEmail = email.Trim();
            var normRole = role.Trim();

            var matchedRole = AllowedRoles.FirstOrDefault(r =>
                string.Equals(r, normRole, StringComparison.OrdinalIgnoreCase));
            if (matchedRole == null)
                throw new ArgumentException("Invalid role.");

            var user = _userRepo.GetByEmail(normEmail, matchedRole);
            if (user == null)
                throw new KeyNotFoundException("User not found.");

            if (string.Equals(user.Status, "Inactive", StringComparison.OrdinalIgnoreCase))
                throw new ArgumentException("User is inactive.");
            if (string.Equals(user.Status, "Locked", StringComparison.OrdinalIgnoreCase))
                throw new ArgumentException("User account is locked.");

            int? resolvedSiteId = null;
            string? siteName = null;

            if (!string.Equals(matchedRole, "Admin", StringComparison.OrdinalIgnoreCase))
            {
                if (!siteId.HasValue)
                    throw new ArgumentException("SiteId is required for non-Admin users.");

                var site = _siteRepo.Get(siteId.Value);
                if (site == null)
                    throw new KeyNotFoundException("Site not found.");
                if (!string.Equals(site.Status, "Active", StringComparison.OrdinalIgnoreCase))
                    throw new ArgumentException("Selected site is not active.");

                resolvedSiteId = site.SiteId;
                siteName = site.Name;
            }
            else if (siteId.HasValue)
            {
                var site = _siteRepo.Get(siteId.Value);
                if (site == null)
                    throw new KeyNotFoundException("Site not found.");
                if (!string.Equals(site.Status, "Active", StringComparison.OrdinalIgnoreCase))
                    throw new ArgumentException("Selected site is not active.");

                resolvedSiteId = site.SiteId;
                siteName = site.Name;
            }

            var token = _jwtTokenService.GenerateToken(user, resolvedSiteId);

            _auditService.CreateAudit(new AuditLogCreateDto
            {
                UserId = user.UserId,
                Action = "Login",
                Resource = "User",
                Metadata = $"{{\"message\":\"User logged in\",\"siteId\":{(resolvedSiteId?.ToString() ?? "null")}}}"
            });

            return new LoginResponseDto
            {
                UserId = user.UserId,
                Name = user.Name,
                Role = user.Role,
                Email = user.Email,
                Status = user.Status,
                ProviderId = user.ProviderId,
                SiteId = resolvedSiteId,
                SiteName = siteName,
                Token = token
            };
        }

        public void Logout(int userId)
        {
            if (userId <= 0)
                throw new ArgumentException("Invalid userId.");

            var user = _userRepo.GetById(userId);
            if (user == null)
                throw new KeyNotFoundException("User not found.");

            _auditService.CreateAudit(new AuditLogCreateDto
            {
                UserId = user.UserId,
                Action = "Logout",
                Resource = "User",
                Metadata = "{\"message\":\"User logged out\"}"
            });
        }

        public SwitchSiteResponseDto SwitchSite(int userId, int siteId)
        {
            var user = _userRepo.GetById(userId);
            if (user == null)
                throw new KeyNotFoundException("User not found.");

            var site = _siteRepo.Get(siteId);
            if (site == null)
                throw new KeyNotFoundException("Site not found.");
            if (!string.Equals(site.Status, "Active", StringComparison.OrdinalIgnoreCase))
                throw new ArgumentException("Selected site is not active.");

            var token = _jwtTokenService.GenerateToken(user, site.SiteId);

            _auditService.CreateAudit(new AuditLogCreateDto
            {
                UserId = user.UserId,
                Action = "SwitchSite",
                Resource = "User",
                Metadata = $"{{\"message\":\"User switched site\",\"siteId\":{site.SiteId}}}"
            });

            return new SwitchSiteResponseDto
            {
                SiteId = site.SiteId,
                SiteName = site.Name,
                Token = token
            };
        }

        public List<AuthSiteDto> GetActiveSites()
        {
            var (sites, _) = _siteRepo.Search(null, "Active", 1, 1000, "name", "asc");
            return sites.Select(s => new AuthSiteDto
            {
                SiteId = s.SiteId,
                Name = s.Name,
                Timezone = s.Timezone
            }).ToList();
        }
    }
}
