using pediatrics_clinic_contracts.Models;
using pediatrics_clinic_persistence.Entities;

namespace pediatrics_clinic_services.Interfaces
{
    public interface IInsuranceProviderService
    {
        Task<Result<List<InsuranceProvider>>> GetAll();
    }
}