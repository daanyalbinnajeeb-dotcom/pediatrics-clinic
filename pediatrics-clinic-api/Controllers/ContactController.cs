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
    public class ContactController(ILogger<ContactController> logger, IContactMessageService contactMessageService) : BaseController(logger)
    {
        [HttpPost]
        public async Task<IActionResult> SaveContactFormAsync([FromBody] CreateContactMessageRequestDto requestDto)
        {
            _logger.LogInformation($"Save contact form");
            Result<BaseReponse> result = await contactMessageService.CreateNewContactMessage(requestDto);
            if (result.IsFailure)
            {
                _logger.LogError($"Failed to Save contact form: {result.ErrorMessage}");
                return StatusCode((int)result.StatusCode, new BaseReponse { Message = result.ErrorMessage });
            }
            _logger.LogInformation($"Contact form saved Successfully");
            return Ok(result.Data);
        }

        [HttpGet]
        [Authorize]
        [RoleAuthorize("Admin")]
        public async Task<IActionResult> GetContactFormAsync()
        {
            _logger.LogInformation($"Save contact form");
            Result<List<ContactMessage>> result = await contactMessageService.GetAllContactMessage();
            if (result.IsFailure)
            {
                _logger.LogError($"Failed to Save contact form: {result.ErrorMessage}");
                return StatusCode((int)result.StatusCode, new BaseReponse { Message = result.ErrorMessage });
            }
            _logger.LogInformation($"Contact form saved Successfully");
            return Ok(result.Data);
        }

        [HttpPut("{id}/read")]
        [Authorize]
        [RoleAuthorize("Admin")]
        public async Task<IActionResult> MarkContactFormAsReadAsync(string id)
        {
            _logger.LogInformation($"Save contact form");
            Result<BaseReponse> result = await contactMessageService.MarkContactMessageRead(id);
            if (result.IsFailure)
            {
                _logger.LogError($"Failed to Save contact form: {result.ErrorMessage}");
                return StatusCode((int)result.StatusCode, new BaseReponse { Message = result.ErrorMessage });
            }
            _logger.LogInformation($"Contact form saved Successfully");
            return Ok(result.Data);
        }
    }
}