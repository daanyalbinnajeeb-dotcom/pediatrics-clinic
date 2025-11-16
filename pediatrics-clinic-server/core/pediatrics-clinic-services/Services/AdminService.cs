using Microsoft.Extensions.Logging;
using pediatrics_clinic_contracts.Models;
using pediatrics_clinic_contracts.Models.Response;
using pediatrics_clinic_persistence.Entities;
using pediatrics_clinic_persistence.Repository.InsuranceProvider;
using pediatrics_clinic_services.Interfaces;
namespace pediatrics_clinic_services.Services
{
    public class AdminService(ILogger<AdminService> _logger, IAppointmentRepository appointmentRepository, IPaymentRepository paymentRepository, IPatientService patientService) : IAdminService
    {

        public async Task<Result<DashboardSummaryResponseDto>> GetDashboardSummaryAsync()
        {
            try
            {
                int todaysAppointmentsCount = await appointmentRepository.CountTodaysTask();
                int pendingPaymentCount = await paymentRepository.CountPendingPayments();

                return Result.Success(new DashboardSummaryResponseDto
                {
                    TodaysAppointmentsCount = todaysAppointmentsCount,
                    PendingPaymentsCount = pendingPaymentCount,
                    PendingTasksCount = 0, // Assuming this is a placeholder for future implementation
                    InventoryAlertsCount = 0 // Assuming this is a placeholder for future implementation
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while fetching dashboard summary");
                return Result.Failed<DashboardSummaryResponseDto>("An error occurred while fetching the dashboard summary");
            }
        }

        public async Task<Result<List<TaskResponseDto>>> GetPendingTaskAsync()
        {
            try
            {
                // Assuming we have a method to get pending tasks, which is not implemented in the provided code
                var appointments = await appointmentRepository.GetAppointmentsByStatusAsync(10);
                List<Task<Result<PopulatedPatientResponse>>> patientTasks = new();
                foreach (var item in appointments)
                {
                    patientTasks.Add(patientService.GetPatientById(item.PatientId));
                }

                var patientResults = await Task.WhenAll(patientTasks);

                var taskResponses = appointments.Select((appointment, index) =>
                {
                    var patientResult = patientResults[index];
                    string patientName = patientResult.IsSuccess ? patientResult.Data.FullName : "Unknown Patient";
                    return new TaskResponseDto
                    {
                        Id = appointment.Id,
                        Type = "Appointment Review",
                        Patient = patientName,
                        Priority = "Medium",
                        DueDate = appointment.Date.ToString("dd/MM/yyyy") // Assuming Date is a DateTime property
                    };
                }).ToList();

                return Result.Success(taskResponses);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while fetching pending tasks");
                return Result.Failed<List<TaskResponseDto>>("An error occurred while fetching pending tasks");
            }
        }
    }
}