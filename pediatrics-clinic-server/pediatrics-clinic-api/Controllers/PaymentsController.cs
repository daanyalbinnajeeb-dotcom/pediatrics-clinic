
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
    [RoleAuthorize("Admin")]
    public class PaymentsController(ILogger<PaymentsController> logger, IPaymentService paymentService) : BaseController(logger)
    {
        [HttpPost]
        public async Task<IActionResult> CreateNewPaymentRequset([FromBody] CreatePaymentRequestDto requestDto)
        {
            _logger.LogInformation($"Create new payment request for PatientId: {requestDto.PatientId}, Amount: {requestDto.Amount}");
            Result<Payment> result = await paymentService.CreateAsync(requestDto);
            if (result.IsFailure)
            {
                _logger.LogError($"Failed to Create appointment: {result.ErrorMessage}");
                return StatusCode((int)result.StatusCode, new BaseReponse { Message = result.ErrorMessage });
            }
            _logger.LogInformation($"Payment request created successfully for PatientId: {requestDto.PatientId}");
            return Ok(result.Data);
        }
    }
}