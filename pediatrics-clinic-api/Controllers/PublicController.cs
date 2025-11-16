namespace pediatrics_clinic_api.Controllers
{
    using Microsoft.AspNetCore.Mvc;
    using pediatrics_clinic_contracts.Models;
    using pediatrics_clinic_contracts.Models.Response;
    using pediatrics_clinic_services.Interfaces;

    [ApiController]
    [Route("api/[controller]")]
    public class PublicController(ILogger<PublicController> logger, IUserService userService) : BaseController(logger)
    {
        [HttpGet("providers")]
        public async Task<IActionResult> GetProvidersAsync()
        {
            _logger.LogInformation($"Fetching all Providers");
            Result<List<ProviderResponse>> result = await userService.GetProviders();
            if (result.IsFailure)
            {
                _logger.LogError($"Failed to fetch Providers: {result.ErrorMessage}");
                return StatusCode((int)result.StatusCode, new BaseReponse { Message = result.ErrorMessage });
            }
            _logger.LogInformation($"Providers Fetched Successfully");
            return Ok(result.Data);
        }
    }
}