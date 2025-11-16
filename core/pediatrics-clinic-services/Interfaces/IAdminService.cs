using pediatrics_clinic_contracts.Models;
using pediatrics_clinic_contracts.Models.Response;

namespace pediatrics_clinic_services.Interfaces
{
    public interface IAdminService
    {
        Task<Result<DashboardSummaryResponseDto>> GetDashboardSummaryAsync();
        Task<Result<List<TaskResponseDto>>> GetPendingTaskAsync();
    }
}