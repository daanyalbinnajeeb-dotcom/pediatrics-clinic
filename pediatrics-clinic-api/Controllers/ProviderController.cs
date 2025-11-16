
namespace pediatrics_clinic_api.Controllers
{
    using Microsoft.AspNetCore.Mvc;
    using pediatrics_clinic_api.Attributes;
    using pediatrics_clinic_contracts.Models;
    using pediatrics_clinic_contracts.Models.Request;
    using pediatrics_clinic_contracts.Models.Response;
    using pediatrics_clinic_persistence.Entities;
    using pediatrics_clinic_services.Interfaces;

    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class ProviderController(ILogger<ProviderController> logger, IPatientService
    patientService, IUserService userService) : BaseController(logger)
    {
        [HttpGet("Patients")]
        [RoleAuthorize("Provider")]
        public async Task<IActionResult> GetAllPatientsAsync()
        {
            _logger.LogInformation($"Fetching all Insurance Providers");
            Result<List<FormattePatientResponse>> result = await patientService.GetAllFormattedPatients();
            if (result.IsFailure)
            {
                _logger.LogError($"Failed to fetch insurance provider: {result.ErrorMessage}");
                return StatusCode((int)result.StatusCode, new BaseReponse { Message = result.ErrorMessage });
            }
            _logger.LogInformation($"Insurance Providers Fetched Successfully");
            return Ok(result.Data);
        }

        [HttpGet("Messages")]
        [RoleAuthorize("Provider")]
        public async Task<IActionResult> GetAllMessagesAsync()
        {
            _logger.LogInformation($"Fetching all Insurance Providers");
            Result<List<FormattePatientResponse>> result = await patientService.GetAllFormattedPatients();
            if (result.IsFailure)
            {
                _logger.LogError($"Failed to fetch insurance provider: {result.ErrorMessage}");
                return StatusCode((int)result.StatusCode, new BaseReponse { Message = result.ErrorMessage });
            }
            _logger.LogInformation($"Insurance Providers Fetched Successfully");
            return Ok(result.Data);
        }

        [HttpPost("Availability")]
        [RoleAuthorize("Provider")]
        public async Task<IActionResult> AddAvailablitlyAsync([FromBody] AvailabilityRequest request)
        {
            _logger.LogInformation($"Fetching all Insurance Providers");
            Result<AvailabilityRequest> result = await userService.SetAvailability(request);
            if (result.IsFailure)
            {
                _logger.LogError($"Failed to fetch insurance provider: {result.ErrorMessage}");
                return StatusCode((int)result.StatusCode, new BaseReponse { Message = result.ErrorMessage });
            }
            _logger.LogInformation($"Insurance Providers Fetched Successfully");
            return Ok(result.Data);
        }

        [HttpGet("Availability/{id}")]
        public async Task<IActionResult> GetAvailabilityAsync(string id)
        {
            _logger.LogInformation($"Fetching all Insurance Providers");
            Result<List<AvailabilityDto>> result = await userService.GetAvailabilityById(id);
            if (result.IsFailure)
            {
                _logger.LogError($"Failed to fetch insurance provider: {result.ErrorMessage}");
                return StatusCode((int)result.StatusCode, new BaseReponse { Message = result.ErrorMessage });
            }
            _logger.LogInformation($"Insurance Providers Fetched Successfully");
            return Ok(result.Data);
        }

        [HttpGet("Availability")]
        public async Task<IActionResult> GetAvailabilityByUserIdAsync([FromBody] UserIdRequest user)
        {
            _logger.LogInformation($"Fetching all Insurance Providers");
            Result<List<AvailabilityDto>> result = await userService.GetAvailabilityById(user.UserId);
            if (result.IsFailure)
            {
                _logger.LogError($"Failed to fetch insurance provider: {result.ErrorMessage}");
                return StatusCode((int)result.StatusCode, new BaseReponse { Message = result.ErrorMessage });
            }
            _logger.LogInformation($"Insurance Providers Fetched Successfully");
            return Ok(result.Data);
        }
    }
}