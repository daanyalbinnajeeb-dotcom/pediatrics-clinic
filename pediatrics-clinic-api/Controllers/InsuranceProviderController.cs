
namespace pediatrics_clinic_api.Controllers
{
    using Microsoft.AspNetCore.Mvc;
    using pediatrics_clinic_contracts.Models;
    using pediatrics_clinic_contracts.Models.Request;
    using pediatrics_clinic_contracts.Models.Response;
    using pediatrics_clinic_persistence.Entities;
    using pediatrics_clinic_services.Interfaces;

    [ApiController]
    [Route("api/insurance-providers")]
    public class InsuranceProviderController(ILogger<InsuranceProviderController> logger, IInsuranceProviderService insuranceProviderService) : BaseController(logger)
    {
        [HttpGet]
        public async Task<IActionResult> GetInsuranceProviderAsync()
        {
            _logger.LogInformation($"Fetching all Insurance Providers");
            Result<List<InsuranceProvider>> result = await insuranceProviderService.GetAll();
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