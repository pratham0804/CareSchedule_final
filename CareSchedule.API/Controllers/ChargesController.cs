using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using CareSchedule.API.Contracts;
using CareSchedule.DTOs;
using CareSchedule.Services.Interface;

namespace CareSchedule.API.Controllers
{
    [ApiController]
    [Route("charges")]
    [Authorize(Roles = "FrontDesk,Admin")]
    public class ChargesController(IBillingService _billingservice) : ControllerBase
    {
        [HttpPost]
        public ActionResult<ApiResponse<ChargeRefResponseDto>> Create([FromBody] CreateChargeRefDto dto)
        {
            var result = _billingservice.CreateCharge(dto);
            return ApiResponse<ChargeRefResponseDto>.Ok(result, "Charge created.");
        }
    }
}
