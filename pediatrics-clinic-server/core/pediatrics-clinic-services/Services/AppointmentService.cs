using Microsoft.Extensions.Logging;
using MongoDB.Driver;
using pediatrics_clinic_contracts.Models;
using pediatrics_clinic_contracts.Models.Request;
using pediatrics_clinic_contracts.Models.Response;
using pediatrics_clinic_persistence.Entities;
using pediatrics_clinic_persistence.Repository.InsuranceProvider;
using pediatrics_clinic_persistence.Repository.Patient;
using pediatrics_clinic_services.Interfaces;
namespace pediatrics_clinic_services.Services
{
    public class AppointmentService(ILogger<AppointmentService> _logger, IPatientRepository patientRepository, IAppointmentRepository appointmentRepository) : IAppointmentService
    {
        public async Task<Result<AppointmentResponseDto>> Create(CreateAppointmentRequestDto requestDto)
        {
            try
            {
                Result<bool> validationResult = requestDto.Validate();
                if (validationResult.IsFailure)
                {
                    return Result.BadRequest<AppointmentResponseDto>(validationResult.ErrorMessage);
                }

                Appointment appointment = await appointmentRepository.InsertAsync(new Appointment
                {
                    PatientId = requestDto.PatientId,
                    ProviderId = requestDto.ProviderId,
                    Date = requestDto.Date,
                    AppointmentType = requestDto.AppointmentType,
                    Notes = requestDto.Notes ?? string.Empty,
                    Status = requestDto.Status,
                    CreatedAt = DateTime.Now,
                    Reason = requestDto.Reason ?? string.Empty
                });

                return Result.Success(new AppointmentResponseDto
                {
                    Id = appointment.Id,
                    PatientId = appointment.PatientId,
                    ProviderId = appointment.ProviderId,
                    Date = appointment.Date,
                    AppointmentType = appointment.AppointmentType,
                    Notes = appointment.Notes,
                    Status = appointment.Status,
                    CreatedAt = appointment.CreatedAt,
                    UpdatedAt = DateTime.UtcNow,
                    Message = "Appointment created successfully."
                });
            }
            catch (System.Exception ex)
            {
                _logger.LogError(ex, "Error creating contact message");
                return Result.Failed<AppointmentResponseDto>("An Error creating contact message.");
            }
        }

        public Task<Result<BaseReponse>> DeleteAppointmentAsync(string id)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(id))
                {
                    return Task.FromResult(Result.BadRequest<BaseReponse>("Appointment ID is required."));
                }

                bool isDeleted = appointmentRepository.DeleteByIdAsync(id).Result;
                if (!isDeleted)
                {
                    return Task.FromResult(Result.NotFound<BaseReponse>("Appointment not found."));
                }

                return Task.FromResult(Result.Success(new BaseReponse { Message = "Appointment deleted successfully." }));
            }
            catch (System.Exception ex)
            {
                _logger.LogError(ex, "Error deleting appointment");
                return Task.FromResult(Result.Failed<BaseReponse>("An error occurred while deleting the appointment."));
            }
        }

        public async Task<Result<List<AdminAppointmentResponseDto>>> GetAppointmentAsync()
        {
            try
            {
                List<Appointment> appointments = await appointmentRepository.GetAppointmentsAsync();
                if (appointments == null || appointments.Count == 0)
                {
                    return Result.NotFound<List<AdminAppointmentResponseDto>>("No appointments found.");
                }

                var data = appointments.Select(appointment =>
                {
                    var patient = appointment.Patient;
                    var patientUser = patient?.User;

                    var firstName = patient?.PersonalInfo?.FirstName ?? patientUser?.FirstName ?? "";
                    var lastName = patient?.PersonalInfo?.LastName ?? patientUser?.LastName ?? "";

                    var patientName = !string.IsNullOrWhiteSpace(firstName) || !string.IsNullOrWhiteSpace(lastName)
                        ? $"{firstName} {lastName}".Trim()
                        : "Unknown Patient";

                    var doctorFirstName = appointment.Provider?.FirstName ?? "";
                    var doctorLastName = appointment.Provider?.LastName ?? "";
                    var doctorName = !string.IsNullOrWhiteSpace(doctorFirstName) || !string.IsNullOrWhiteSpace(doctorLastName)
                        ? $"Dr. {doctorFirstName} {doctorLastName}".Trim()
                        : "Unknown Doctor";

                    return new AdminAppointmentResponseDto
                    {
                        Id = appointment.Id,
                        PatientName = patientName,
                        DoctorName = doctorName,
                        AppointmentDateTime = appointment.Date.ToString("o"), // ISO format
                        AppointmentType = appointment.AppointmentType,
                        Status = appointment.Status,
                        Reason = appointment.Reason,
                    };
                }).ToList();

                return Result.Success(data);
            }
            catch (System.Exception ex)
            {
                _logger.LogError(ex, "Error fetching appointments");
                return Result.Failed<List<AdminAppointmentResponseDto>>("An error occurred while fetching appointments.");
            }
        }

        public async Task<Result<AppointmentResponseDto>> UpdateStatusAsync(string id, UpdateAppointmentStatusRequestDto requestDto)
        {
            try
            {
                var update = Builders<Appointment>.Update.Set("Status", requestDto.Status);

                var options = new FindOneAndUpdateOptions<Appointment>
                {
                    ReturnDocument = ReturnDocument.After
                };
                Appointment? appointment = await appointmentRepository.FindOneAndUpdateAsync(p => p.Id == id, update, options);
                if (appointment == null)
                {
                    _logger.LogWarning($"Appointment with ID {id} not found.");
                    return Result.NotFound<AppointmentResponseDto>($"Appointment with ID {id} not found.");
                }

                return Result.Success(new AppointmentResponseDto
                {
                    Id = appointment.Id,
                    PatientId = appointment.PatientId,
                    ProviderId = appointment.ProviderId,
                    Date = appointment.Date,
                    AppointmentType = appointment.AppointmentType,
                    Notes = appointment.Notes,
                    Status = appointment.Status,
                    CreatedAt = appointment.CreatedAt,
                    UpdatedAt = DateTime.UtcNow,
                    Message = "Appointment status updated successfully."
                });
            }
            catch (System.Exception)
            {
                _logger.LogError($"Error updating status for appointment with ID {id}");
                return Result.Failed<AppointmentResponseDto>("An error occurred while updating the appointment status.");
            }
        }

        public async Task<List<ProviderAppointmentDto>> GetAppointmentsForProviderAsync(string providerId)
        {
            var appointments = await appointmentRepository.GetAppointmentsByProviderIdAsync(providerId);

            var result = new List<ProviderAppointmentDto>();

            foreach (var appointment in appointments)
            {
                var patient = await patientRepository.GetByIdAsync(appointment.PatientId);
                var personalInfo = patient?.PersonalInfo;
                var userInfo = patient?.User;

                string patientName = "Unknown Patient";
                if (personalInfo != null || userInfo != null)
                {
                    var firstName = personalInfo?.FirstName ?? userInfo?.FirstName ?? "";
                    var lastName = personalInfo?.LastName ?? userInfo?.LastName ?? "";
                    patientName = $"{firstName} {lastName}".Trim();
                }

                var dto = new ProviderAppointmentDto
                {
                    Id = appointment.Id,
                    PatientId = appointment.PatientId,
                    PatientName = patientName,
                    AppointmentDateTime = appointment.Date,
                    AppointmentType = appointment.AppointmentType ?? "General Checkup",
                    Status = appointment.Status,
                    Reason = appointment.Reason,
                    Notes = appointment.Notes
                };

                result.Add(dto);
            }

            return result;
        }
    }
}