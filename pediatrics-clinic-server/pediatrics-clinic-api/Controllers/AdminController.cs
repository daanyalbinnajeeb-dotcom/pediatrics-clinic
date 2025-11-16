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
    public class AdminController(ILogger<AdminController> logger, IAdminService adminService, IAppointmentService appointmentService, IPatientService patientService, IPaymentService paymentService, IContactMessageService contactMessageService, IUserService userService) : BaseController(logger)
    {
        [HttpGet("home-stats")]
        public async Task<IActionResult> GetHostStatsAsync()
        {
            _logger.LogInformation($"Fetching dashboard summary");
            Result<DashboardSummaryResponseDto> result = await adminService.GetDashboardSummaryAsync();
            if (result.IsFailure)
            {
                _logger.LogError($"Failed to fetch dashboard summary: {result.ErrorMessage}");
                return StatusCode((int)result.StatusCode, new BaseReponse { Message = result.ErrorMessage });
            }
            _logger.LogInformation($"Dashboard summary fetched successfully");
            return Ok(result.Data);
        }

        [HttpGet("pending-tasks")]
        public async Task<IActionResult> GetPendingTaskAsync()
        {
            _logger.LogInformation($"Save contact form");
            Result<List<TaskResponseDto>> result = await adminService.GetPendingTaskAsync();
            if (result.IsFailure)
            {
                _logger.LogError($"Failed to Save contact form: {result.ErrorMessage}");
                return StatusCode((int)result.StatusCode, new BaseReponse { Message = result.ErrorMessage });
            }
            _logger.LogInformation($"Contact form saved Successfully");
            return Ok(result.Data);
        }

        [HttpGet("appointments")]
        public async Task<IActionResult> GetAppointmentsAsync()
        {
            _logger.LogInformation($"Save contact form");
            Result<List<AdminAppointmentResponseDto>> result = await appointmentService.GetAppointmentAsync();
            if (result.IsFailure)
            {
                _logger.LogError($"Failed to Save contact form: {result.ErrorMessage}");
                return StatusCode((int)result.StatusCode, new BaseReponse { Message = result.ErrorMessage });
            }
            _logger.LogInformation($"Contact form saved Successfully");
            return Ok(result.Data);
        }

        [HttpGet("payments")]
        public async Task<IActionResult> GetPaymentsAsync()
        {
            _logger.LogInformation($"Save contact form");
            Result<List<Payment>> result = await paymentService.GetAllPaymentsAsync();
            if (result.IsFailure)
            {
                _logger.LogError($"Failed to Save contact form: {result.ErrorMessage}");
                return StatusCode((int)result.StatusCode, new BaseReponse { Message = result.ErrorMessage });
            }
            _logger.LogInformation($"Contact form saved Successfully");
            return Ok(result.Data);
        }

        [HttpGet("contact-messages")]
        public async Task<IActionResult> GetContactMessageAsync()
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

        [HttpGet("users")]
        public async Task<IActionResult> GetAllUserAsync()
        {
            _logger.LogInformation($"Save contact form");
            Result<List<ProviderResponse>> result = await userService.GetUsers();
            if (result.IsFailure)
            {
                _logger.LogError($"Failed to Save contact form: {result.ErrorMessage}");
                return StatusCode((int)result.StatusCode, new BaseReponse { Message = result.ErrorMessage });
            }
            _logger.LogInformation($"Contact form saved Successfully");
            return Ok(result.Data);
        }

        [HttpDelete("users/{id}")]
        public async Task<IActionResult> DeleteAsync(string id)
        {
            _logger.LogInformation($"Deleting user with Id: {id}");
            Result<BaseReponse> result = await userService.DeleteUser(id);
            if (result.IsFailure)
            {
                _logger.LogError($"Failed to delete user: {result.ErrorMessage}");
                return StatusCode((int)result.StatusCode, new BaseReponse { Message = result.ErrorMessage });
            }
            _logger.LogInformation($"User deleted successfully");
            return Ok(new BaseReponse { Message = "User deleted successfully" });
        }

        [HttpGet("patients")]
        public async Task<IActionResult> GetPatientsAsync()
        {
            _logger.LogInformation($"Save contact form");
            List<AdminPatientResponseDto> result = await patientService.GetAllPatientsAsync();
           if(result == null || !result.Any())
            {
                _logger.LogError($"Failed to fetch patients");
                return NotFound(new BaseReponse { Message = "No patients found." });
            }
            _logger.LogInformation($"Patients fetched successfully");
            return Ok(result);
        }

        [HttpGet("inventory-alerts")]
        public IActionResult GetinventoryAllerts()
        {
            var inventoryAlerts = new List<object>
                                    {
                                        new
                                        {
                                            Id = "1",
                                            Item = "Bandages",
                                            CurrentStock = 15,
                                            MinimumStock = 25,
                                            Status = "Low"
                                        },
                                        new
                                        {
                                            Id = "2",
                                            Item = "Syringes",
                                            CurrentStock = 45,
                                            MinimumStock = 30,
                                            Status = "Adequate"
                                        },
                                        new
                                        {
                                            Id = "3",
                                            Item = "Thermometers",
                                            CurrentStock = 8,
                                            MinimumStock = 15,
                                            Status = "Low"
                                        }
                                    };
            return Ok(inventoryAlerts);
        }
    }
}