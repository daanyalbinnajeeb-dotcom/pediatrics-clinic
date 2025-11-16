
namespace pediatrics_clinic_api.Controllers
{
    using Microsoft.AspNetCore.Mvc;
    using pediatrics_clinic_api.Attributes;
    using pediatrics_clinic_contracts.Models;
    using pediatrics_clinic_contracts.Models.Request;
    using pediatrics_clinic_contracts.Models.Response;
    using pediatrics_clinic_services.Interfaces;

    [ApiController]
    [Route("api/[controller]")]
    public class AppointmentsController(ILogger<AppointmentsController> logger, IAppointmentService appointmentService) : BaseController(logger)
    {
        [HttpGet("provider")]
        [Authorize]
        [RoleAuthorize("Provider")]
        public async Task<IActionResult> GetProvider([FromQuery] string id)
        {
            try
            {
                object userIdObj = null;
                if (HttpContext.Items.TryGetValue("User", out userIdObj))
                { }
                var userId = id;
                if (userId == null && userIdObj != null)
                {
                    // Try to cast to dynamic to access Id property
                    try
                    {
                        userId = (userIdObj as dynamic).Id;
                    }
                    catch
                    {
                        _logger.LogError("Unable to retrieve user Id from HttpContext.Items[\"User\"]");
                        return StatusCode(500, new BaseReponse { Message = "Unable to retrieve user Id." });
                    }
                }
                var appointments = await appointmentService.GetAppointmentsForProviderAsync(userId);
                return Ok(appointments);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching provider appointments");
                return StatusCode(500, new { message = "Server error fetching appointments" });
            }
        }

        [HttpPost]
        public async Task<IActionResult> GetInsuranceProviderAsync([FromBody] CreateAppointmentRequestDto requestDto)
        {
            _logger.LogInformation($"Create appointment attempt for PatientId: {requestDto.PatientId}, ProviderId: {requestDto.ProviderId}, Date: {requestDto.Date}");
            Result<AppointmentResponseDto> result = await appointmentService.Create(requestDto);
            if (result.IsFailure)
            {
                _logger.LogError($"Failed to Create appointment: {result.ErrorMessage}");
                return StatusCode((int)result.StatusCode, new BaseReponse { Message = result.ErrorMessage });
            }
            _logger.LogInformation($"Appointment created successfully: {result.Data.Id} for PatientId: {result.Data.PatientId}, ProviderId: {result.Data.ProviderId}");
            return Ok(result.Data);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteAppointmentAsync(string id)
        {
            _logger.LogInformation($"Delete appointment attempt for AppointmentId: {id}");
            Result<BaseReponse> result = await appointmentService.DeleteAppointmentAsync(id);
            if (result.IsFailure)
            {
                _logger.LogError($"Failed to delete appointment: {result.ErrorMessage}");
                return StatusCode((int)result.StatusCode, new BaseReponse { Message = result.ErrorMessage });
            }
            _logger.LogInformation($"Appointment deleted successfully: {id}");
            return Ok(new BaseReponse { Message = "Appointment deleted successfully." });
        }

        [HttpPut("{id}/status")]
        public async Task<IActionResult> UpdateStatusAsync(string id, [FromBody] UpdateAppointmentStatusRequestDto requestDto)
        {
            _logger.LogInformation($"Update appointment status attempt for AppointmentId: {id}, New Status: {requestDto.Status}");
            Result<AppointmentResponseDto> result = await appointmentService.UpdateStatusAsync(id, requestDto);
            if (result.IsFailure)
            {
                _logger.LogError($"Failed to update appointment status: {result.ErrorMessage}");
                return StatusCode((int)result.StatusCode, new BaseReponse { Message = result.ErrorMessage });
            }
            _logger.LogInformation($"Appointment status updated successfully: {id} to {result.Data.Status}");
            return Ok(result.Data);
        }
    }
}