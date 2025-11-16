using pediatrics_clinic_contracts.Models;
using pediatrics_clinic_contracts.Models.Request;
using pediatrics_clinic_contracts.Models.Response;

namespace pediatrics_clinic_services.Interfaces
{
    public interface IAppointmentService
    {
        Task<Result<AppointmentResponseDto>> Create(CreateAppointmentRequestDto requestDto);
        Task<Result<BaseReponse>> DeleteAppointmentAsync(string id);
         Task<List<ProviderAppointmentDto>> GetAppointmentsForProviderAsync(string providerId);
        Task<Result<List<AdminAppointmentResponseDto>>> GetAppointmentAsync();
        Task<Result<AppointmentResponseDto>> UpdateStatusAsync(string id, UpdateAppointmentStatusRequestDto requestDto);
    }
}