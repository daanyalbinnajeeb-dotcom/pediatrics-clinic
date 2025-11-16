namespace pediatrics_clinic_persistence.Repository.InsuranceProvider
{
    using System.Collections.Generic;
    using System.Threading.Tasks;
    using MongoDB.Driver;
    using pediatrics_clinic_contracts.Interfaces;
    using pediatrics_clinic_contracts.Models;
    using pediatrics_clinic_persistence.Common.Repository;
    using pediatrics_clinic_persistence.Entities;

    public class InsuranceProviderRepository(IMongoClient client, IMongoDbSettings mongoDbSettings) : Repository<Entities.InsuranceProvider>(client, mongoDbSettings), IInsuranceProviderRepository
    {
        public async Task<Result<List<InsuranceProvider>>> GetAll()
        {
            try
            {
                var insuranceProviders = await _dbCollection.FindAsync(_ => true);
                var resultList = await insuranceProviders.ToListAsync();
                return  Result.Success<List<InsuranceProvider>>(resultList);
            }
            catch (Exception ex)
            {
                return Result.Failed<List<InsuranceProvider>>(ex.Message);
            }
        }
    }
}