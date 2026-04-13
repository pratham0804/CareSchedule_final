using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using CareSchedule.API.Contracts;
using CareSchedule.DTOs;
using CareSchedule.Services.Interface;

namespace CareSchedule.API.Controllers
{
    [ApiController]
    [Route("blackouts")]
    [Authorize(Roles = "Admin")]
    public class BlackoutsController(IAvailabilityService _availabilityService) : ControllerBase
    {
        [HttpPost]
        public ActionResult<ApiResponse<BlackoutResponseDto>> Create([FromBody] CreateBlackoutRequestDto dto)
        {
            var result = _availabilityService.CreateBlackout(dto);
            return ApiResponse<BlackoutResponseDto>.Ok(result, "Blackout created.");
        }

        [HttpDelete("{blackoutId:int}")]
        public ActionResult<ApiResponse<object>> Cancel(int blackoutId)
        {
            _availabilityService.CancelBlackout(blackoutId);
            return ApiResponse<object>.Ok(null, "Blackout cancelled.");
        }

        [HttpGet]
        public ActionResult<ApiResponse<IEnumerable<BlackoutResponseDto>>> List(
            [FromQuery] int siteId,
            [FromQuery] string? startDate,
            [FromQuery] string? endDate)
        {
            var data = _availabilityService.ListBlackouts(siteId, startDate, endDate);
            return ApiResponse<IEnumerable<BlackoutResponseDto>>.Ok(data, "Blackouts fetched.");
        }
    }
}
