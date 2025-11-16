namespace pediatrics_clinic_api.Controllers
{
    using System.Net;
    using Microsoft.AspNetCore.Mvc;
    using pediatrics_clinic_contracts.Models;
    using pediatrics_clinic_contracts.Models.Request;
    using pediatrics_clinic_contracts.Models.Response;
    using pediatrics_clinic_services.Interfaces;

    [ApiController]
    [Route("api/[controller]")]
    public class PatientsController(ILogger<PatientsController> logger, IPatientService patientService) : BaseController(logger)
    {
        [HttpPost("register")]
        public async Task<IActionResult> RegisterAsync([FromBody] RegisterPatientRequestDto request)
        {
            _logger.LogInformation($"Patient register attempt for email: ${request.Email}");
            Result<NewPatientCreateResponse> result = await patientService.CreatePatientAsync(request);
            if (result.IsFailure)
            {
                _logger.LogError($"Patient registration failed: {result.ErrorMessage}");
                return StatusCode((int)result.StatusCode, new BaseReponse { Message = result.ErrorMessage });
            }
            _logger.LogInformation($"Patient Register Successfully: ${result.Data.User.UserName} (${result.Data.User.Role})");
            return Ok(result.Data);
        }

        [HttpPost]
        public IActionResult RegisterPatient([FromBody] RegisterPatientRequestDto request)
        {
            _logger.LogInformation($"createPatient function not implemented for direct use yet. Use /patients/register for patient registration.");
            return StatusCode((int)HttpStatusCode.NotImplemented, new BaseReponse { Message = "createPatient function not implemented for direct use yet. Use /patients/register for patient registration." }); ;
        }

        [HttpGet]
        public async Task<IActionResult> GetPatientAsync()
        {
            _logger.LogInformation($"Fetching all patients");
            Result<List<PopulatedPatientResponse>> result = await patientService.GetPatients();
            if (result.IsFailure)
            {
                _logger.LogError($"Patient registration failed: {result.ErrorMessage}");
                return StatusCode((int)result.StatusCode, new BaseReponse { Message = result.ErrorMessage });
            }
            _logger.LogInformation($"Patients Fetched Successfully");
            return Ok(result.Data);
        }

        [HttpGet("user/{userId}")]
        public async Task<IActionResult> GetPatientByUserIdAsync(string userId)
        {
            _logger.LogInformation($"Fetching all patients");
            Result<PopulatedPatientResponse> result = await patientService.GetPatientByUserId(userId);
            if (result.IsFailure)
            {
                _logger.LogError($"Patient registration failed: {result.ErrorMessage}");
                return StatusCode((int)result.StatusCode, new BaseReponse { Message = result.ErrorMessage });
            }
            _logger.LogInformation($"Patients Fetched Successfully");
            return Ok(result.Data);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetPatientByIdAsync(string id)
        {
            _logger.LogInformation($"Fetching all patients");
            Result<PopulatedPatientResponse> result = await patientService.GetPatientById(id);
            if (result.IsFailure)
            {
                _logger.LogError($"Patient registration failed: {result.ErrorMessage}");
                return StatusCode((int)result.StatusCode, new BaseReponse { Message = result.ErrorMessage });
            }
            _logger.LogInformation($"Patients Fetched Successfully");
            return Ok(result.Data);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeletePatientByIdAsync(string id)
        {
            _logger.LogInformation($"Fetching all patients");
            Result<PopulatedPatientResponse> result = await patientService.GetPatientById(id);
            if (result.IsFailure)
            {
                _logger.LogError($"Patient registration failed: {result.ErrorMessage}");
                return StatusCode((int)result.StatusCode, new BaseReponse { Message = result.ErrorMessage });
            }
            _logger.LogInformation($"Patients Fetched Successfully");
            return Ok(result.Data);
        }
    }
}