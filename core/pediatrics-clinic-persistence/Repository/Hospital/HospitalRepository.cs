namespace pediatrics_clinic_persistence.Repository.Patient
{
    using System.Threading.Tasks;
    using MongoDB.Driver;
    using pediatrics_clinic_contracts.Interfaces;
    using pediatrics_clinic_contracts.Models;
    using pediatrics_clinic_persistence.Common.Repository;
    public class HospitalRepository(IMongoClient client, IMongoDbSettings mongoDbSettings) : Repository<Entities.Hospital>(client, mongoDbSettings), IHospitalRepository
    {
        public async Task<Result<bool>> IsHospitalExistsWithNameAsync(string name)
        {
            return await _dbCollection.Find(x => x.Name == name)
                 .FirstOrDefaultAsync()
                 .ContinueWith(task =>
                 {
                     if (task.IsCompletedSuccessfully)
                     {
                         return Result.Success<bool>(task.Result != null);
                     }
                     else
                     {
                         return Result.Failed<bool>("Error checking if hospital exists with name");
                     }
                 });
        }
    }
}