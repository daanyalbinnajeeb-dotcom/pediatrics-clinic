using Microsoft.Extensions.Logging;
using pediatrics_clinic_contracts.Models;
using pediatrics_clinic_persistence.Entities;
using pediatrics_clinic_persistence.Repository.InsuranceProvider;
using pediatrics_clinic_services.Interfaces;
namespace pediatrics_clinic_services.Services
{
    public class InsuranceProviderService(ILogger<InsuranceProviderService> _logger, IInsuranceProviderRepository _insuranceProviderRepository) : IInsuranceProviderService
    {

        public async Task<Result<List<InsuranceProvider>>> GetAll()
        {
            try
            {
                return await _insuranceProviderRepository.GetAll();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching insurance providers");
                return Result.Failed<List<InsuranceProvider>>("An error occurred while fetching insurance providers.");
            }
        }
    }
}