namespace pediatrics_clinic_persistence.Repository.InsuranceProvider
{
    using pediatrics_clinic_contracts.Models;
    using pediatrics_clinic_persistence.Common.Repository;
    using pediatrics_clinic_persistence.Entities;

    public interface IInsuranceProviderRepository : IRepository<Entities.InsuranceProvider>
    {
        Task<Result<List<InsuranceProvider>>> GetAll();
    }
}