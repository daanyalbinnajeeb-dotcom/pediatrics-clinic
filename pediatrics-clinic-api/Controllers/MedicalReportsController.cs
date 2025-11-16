
namespace pediatrics_clinic_api.Controllers
{
    using Microsoft.AspNetCore.Mvc;
    using pediatrics_clinic_api.Attributes;
    using pediatrics_clinic_contracts.Enumerations;
    using pediatrics_clinic_contracts.Models;
    using pediatrics_clinic_contracts.Models.Request;
    using pediatrics_clinic_contracts.Models.Response;
    using pediatrics_clinic_persistence.Entities;
    using pediatrics_clinic_services.Interfaces;

    [ApiController]
    [Route("api/[controller]")]
    public class MedicalReportsController(ILogger<MedicalReportsController> logger, IMedicalRecordService medicalRecordService) : BaseController(logger)
    {
        [HttpGet]
        public async Task<IActionResult> GetHospitalsAsync()
        {
            _logger.LogInformation($"Fetching all Hospitals");
            Result<List<MedicalRecord>> result = await medicalRecordService.GetAll();
            if (result.IsFailure)
            {
                _logger.LogError($"Failed to fetch hospitals: {result.ErrorMessage}");
                return StatusCode((int)result.StatusCode, new BaseReponse { Message = result.ErrorMessage });
            }
            _logger.LogInformation($"Hospitals Fetched Successfully");
            return Ok(result.Data);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetHospitalsAsync(string id)
        {
            _logger.LogInformation($"Fetching all Hospitals");
            Result<MedicalRecord> result = await medicalRecordService.GetById(id);
            if (result.IsFailure)
            {
                _logger.LogError($"Failed to fetch hospitals: {result.ErrorMessage}");
                return StatusCode((int)result.StatusCode, new BaseReponse { Message = result.ErrorMessage });
            }
            _logger.LogInformation($"Hospitals Fetched Successfully");
            return Ok(result.Data);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteMedicalRecordAsync(string id)
        {
            _logger.LogInformation($"Fetching all Hospitals");
            Result<BaseReponse> result = await medicalRecordService.DeleteById(id);
            if (result.IsFailure)
            {
                _logger.LogError($"Failed to fetch hospitals: {result.ErrorMessage}");
                return StatusCode((int)result.StatusCode, new BaseReponse { Message = result.ErrorMessage });
            }
            _logger.LogInformation($"Hospitals Fetched Successfully");
            return Ok(result.Data);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateMedicalRecordAsync(string id, [FromBody] UpdateMedicalRecordRequestDto dto)
        {
            Result<MedicalRecord> result = await medicalRecordService.UpdateMedicalRecordAsync(id, dto);
            if (result.IsFailure)
            {
                _logger.LogError($"Failed to update medical record: {result.ErrorMessage}");
                return StatusCode((int)result.StatusCode, new BaseReponse { Message = result.ErrorMessage });
            }
            _logger.LogInformation($"Medical record updated successfully");
            return Ok(result.Data);
        }

        [HttpPost]
        public async Task<IActionResult> CreateHospitalsAsync([FromBody] CreateMedicalRecordRequestDto requestDto)
        {
            Result<MedicalRecord> result = await medicalRecordService.CreateAsync(requestDto);
            if (result.IsFailure)
            {
                _logger.LogError($"Medical record registration failed: {result.ErrorMessage}");
                return StatusCode((int)result.StatusCode, new BaseReponse { Message = result.ErrorMessage });
            }
            _logger.LogInformation($"Medical record Registered Successfully");
            return Ok(result.Data);
        }
    }
}