
namespace pediatrics_clinic_api.Controllers
{
    using Microsoft.AspNetCore.Mvc;
    using pediatrics_clinic_api.Attributes;
    using pediatrics_clinic_contracts.Enumerations;
    using pediatrics_clinic_contracts.Models;
    using pediatrics_clinic_contracts.Models.Request;
    using pediatrics_clinic_contracts.Models.Response;
    using pediatrics_clinic_services.Interfaces;

    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    [RoleAuthorize("Admin")]
    public class HospitalsController(ILogger<HospitalsController> logger, IHospitalService hospitalService) : BaseController(logger)
    {
        [HttpGet]
        public async Task<IActionResult> GetHospitalsAsync()
        {
            _logger.LogInformation($"Fetching all Hospitals");
            Result<List<HospitalResponse>> result = await hospitalService.GetHospitals();
            if (result.IsFailure)
            {
                _logger.LogError($"Failed to fetch hospitals: {result.ErrorMessage}");
                return StatusCode((int)result.StatusCode, new BaseReponse { Message = result.ErrorMessage });
            }
            _logger.LogInformation($"Hospitals Fetched Successfully");
            return Ok(result.Data);
        }

        [HttpPost]
        public async Task<IActionResult> CreateHospitalsAsync([FromBody] CreateHospitalRequestDto requestDto)
        {
            _logger.LogInformation($"Creating new Hospital with name : {requestDto.Name}");
            Result<HospitalResponse> result = await hospitalService.CreateHospitalAsync(requestDto);
            if (result.IsFailure)
            {
                _logger.LogError($"Hospital registration failed: {result.ErrorMessage}");
                return StatusCode((int)result.StatusCode, new BaseReponse { Message = result.ErrorMessage });
            }
            _logger.LogInformation($"Hospital Registered Successfully");
            return Ok(result.Data);
        }
    }
}