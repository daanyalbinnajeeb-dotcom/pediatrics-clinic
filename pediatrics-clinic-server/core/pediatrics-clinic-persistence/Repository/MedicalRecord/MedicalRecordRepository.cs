namespace pediatrics_clinic_persistence.Repository.MedicalRecord
{
    using System.Threading.Tasks;
    using MongoDB.Driver;
    using pediatrics_clinic_contracts.Interfaces;
    using pediatrics_clinic_contracts.Models;
    using pediatrics_clinic_contracts.Models.Request;
    using pediatrics_clinic_persistence.Common.Repository;
    using pediatrics_clinic_persistence.Entities;

    public class MedicalRecordRepository(IMongoClient client, IMongoDbSettings mongoDbSettings) : Repository<Entities.MedicalRecord>(client, mongoDbSettings), IMedicalRecordRepository
    {
        public async Task<bool> DeleteAsync(string id)
        {
            try
            {
                return await _dbCollection.DeleteOneAsync(x => x.Id == id)
                    .ContinueWith(task =>
                    {
                        if (task.IsCompletedSuccessfully)
                        {
                            return task.Result.DeletedCount > 0;
                        }
                        else
                        {
                            throw new Exception("Error deleting medical record", task.Exception);
                        }
                    });
            }
            catch (System.Exception)
            {
                return false;
            }
            ;
        }

        public async Task<Result<MedicalRecord>> UpdateMedicalRecordAsync(string id, UpdateMedicalRecordRequestDto dto)
        {
            try
            {
                var filter = Builders<MedicalRecord>.Filter.Eq(r => r.Id, id);
                var updateDef = new List<UpdateDefinition<MedicalRecord>>();

                if (dto.Date.HasValue)
                    updateDef.Add(Builders<MedicalRecord>.Update.Set(r => r.Date, dto.Date.Value));

                if (!string.IsNullOrWhiteSpace(dto.Details))
                    updateDef.Add(Builders<MedicalRecord>.Update.Set(r => r.Details, dto.Details));

                if (!string.IsNullOrWhiteSpace(dto.Doctor))
                    updateDef.Add(Builders<MedicalRecord>.Update.Set(r => r.Doctor, dto.Doctor));

                if (!updateDef.Any())
                    return Result.BadRequest<MedicalRecord>("No fields provided to update.");

                var update = Builders<MedicalRecord>.Update.Combine(updateDef);

                var options = new FindOneAndUpdateOptions<MedicalRecord>
                {
                    ReturnDocument = ReturnDocument.After
                };

                var updatedRecord = await _dbCollection.FindOneAndUpdateAsync(filter, update, options);

                if (updatedRecord == null)
                    return Result.NotFound<MedicalRecord>("Medical record not found.");

                return Result.Success(updatedRecord);
            }
            catch (Exception)
            {
                return Result.Failed<MedicalRecord>("Error updating medical record");
            }
        }
    }
}