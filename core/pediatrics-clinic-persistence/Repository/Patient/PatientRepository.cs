namespace pediatrics_clinic_persistence.Repository.Patient
{
    using MongoDB.Driver;
    using pediatrics_clinic_contracts.Interfaces;
    using pediatrics_clinic_contracts.Models.Request;
    using pediatrics_clinic_persistence.Common.Repository;
    public class PatientRepository(IMongoClient client, IMongoDbSettings mongoDbSettings) : Repository<Entities.Patient>(client, mongoDbSettings), IPatientRepository
    {
        public async Task<Entities.Patient> GetPatientByUserIdAsync(string userId)
        {
            var patient = await _dbCollection.Find(x => x.UserId == userId).FirstOrDefaultAsync();
            if (patient == null)
                throw new InvalidOperationException($"Patient with UserId '{userId}' not found.");
            return patient;
        }

        public async Task<IEnumerable<Entities.Patient>> GetAllPatientsAsync()
        {
            return await _dbCollection.Find(_ => true).ToListAsync();
        }

        public Task<bool> DeleteByIdAsync(string id)
        {
            return _dbCollection.DeleteOneAsync(x => x.Id == id).ContinueWith(task =>
            {
                if (task.IsFaulted)
                {
                    throw new InvalidOperationException($"Error deleting patient with Id '{id}': {task.Exception?.Message}");
                }
                return task.Result.DeletedCount > 0;
            });
        }

        public async Task<List<Entities.Patient>> GetAllWithUserAndProviderAsync()
        {
            var patients = await _dbCollection
                .Find(Builders<Entities.Patient>.Filter.Empty)
                .ToListAsync();

            foreach (var patient in patients)
            {
                if (!string.IsNullOrEmpty(patient.UserId))
                    patient.User = await _db.GetCollection<Entities.User>(mongoDbSettings.Collections.User).Find(u => u.Id == patient.UserId).FirstOrDefaultAsync();

                if (!string.IsNullOrEmpty(patient.AssignedProviderId))
                    patient.AssignedProvider = await _db.GetCollection<Entities.User>(mongoDbSettings.Collections.User).Find(u => u.Id == patient.AssignedProviderId).FirstOrDefaultAsync();
            }

            return patients;
        }
    }
}