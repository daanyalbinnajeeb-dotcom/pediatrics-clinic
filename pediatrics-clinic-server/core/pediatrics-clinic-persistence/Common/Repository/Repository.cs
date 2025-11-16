namespace pediatrics_clinic_persistence.Common.Repository
{
    using MongoDB.Driver;
    using pediatrics_clinic_contracts.Interfaces;
    using pediatrics_clinic_persistence.Common.Entities;
    using pediatrics_clinic_persistence.Entities;

    public class Repository<TEntity> : IRepository<TEntity> where TEntity : BaseEnity
    {
        protected readonly IMongoCollection<TEntity> _dbCollection;
        protected readonly IMongoDatabase _db;
        private readonly IMongoDbSettings _mongoDbSettings;
        public Repository(IMongoClient client, IMongoDbSettings mongoDbSettings)
        {
            _mongoDbSettings = mongoDbSettings;
            _db = client.GetDatabase(mongoDbSettings.DatabaseName);
            _dbCollection = _db.GetCollection<TEntity>(GetDbCollectionName());
        }

        private string GetDbCollectionName()
        {
            switch (typeof(TEntity).Name)
            {
                case nameof(User):
                    return _mongoDbSettings.Collections.User;
                case nameof(Patient):
                    return _mongoDbSettings.Collections.Patient;
                case nameof(Hospital):
                    return _mongoDbSettings.Collections.Hospital;
                case nameof(ContactMessage):
                    return _mongoDbSettings.Collections.ContactMessage;
                case nameof(InsuranceProvider):
                    return _mongoDbSettings.Collections.InsuranceProvider;
                case nameof(MedicalRecord):
                    return _mongoDbSettings.Collections.MedicalRecord;
                case nameof(Appointment):
                    return _mongoDbSettings.Collections.Appointments;
                case nameof(Payment):
                    return _mongoDbSettings.Collections.Payment;
                default:
                    throw new NotImplementedException($"No collection mapping found for {typeof(TEntity).Name}");
            }
        }

        public async Task<TEntity?> GetByIdAsync(string id)
        {
            return await _dbCollection.FindAsync(x => x.Id == id)
                .ContinueWith(task =>
                {
                    if (task.IsCompletedSuccessfully)
                    {
                        return task.Result.FirstOrDefault();
                    }
                    else
                    {
                        throw new Exception("Error retrieving entity by ID", task.Exception);
                    }
                });
        }

        public async Task<IEnumerable<TEntity>> GetAllAsync()
        {
            return await _dbCollection.FindAsync(_ => true)
                 .ContinueWith(task =>
                 {
                     if (task.IsCompletedSuccessfully)
                     {
                         return task.Result.ToList();
                     }
                     else
                     {
                         throw new Exception("Error retrieving all entities", task.Exception);
                     }
                 });
        }
        
        public async Task<TEntity> InsertAsync(TEntity entity)
        {
            return await _dbCollection.InsertOneAsync(entity)
                .ContinueWith(task =>
                {
                    if (task.IsCompletedSuccessfully)
                    {
                        return entity;
                    }
                    else
                    {
                        throw new Exception("Error inserting entity", task.Exception);
                    }
                });
        }
        public async Task<TEntity> UpdateAsync(TEntity entity)
        {
            return await _dbCollection.FindOneAndReplaceAsync<TEntity>(
                x => x.Id == entity.Id, 
                entity, 
                new FindOneAndReplaceOptions<TEntity, TEntity> { ReturnDocument = ReturnDocument.After },
                System.Threading.CancellationToken.None)
                .ContinueWith(task =>
                {
                    if (task.IsCompletedSuccessfully)
                    {
                        return task.Result;
                    }
                    else
                    {
                        throw new Exception("Error updating entity", task.Exception);
                    }
                });
        }
    }
}