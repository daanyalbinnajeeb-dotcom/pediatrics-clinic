namespace pediatrics_clinic_persistence.Repository.ContactMessage
{
    using System.Threading.Tasks;
    using MongoDB.Driver;
    using pediatrics_clinic_contracts.Interfaces;
    using pediatrics_clinic_contracts.Models;
    using pediatrics_clinic_persistence.Common.Repository;
    public class ContactMessageRepository(IMongoClient client, IMongoDbSettings mongoDbSettings) : Repository<Entities.ContactMessage>(client, mongoDbSettings), IContactMessageRepository
    {
        public async Task<Result<bool>> MarkAsReadAsync(string id)
        {
            try
            {
                var filter = Builders<Entities.ContactMessage>.Filter.Eq(m => m.Id, id);
                var update = Builders<Entities.ContactMessage>.Update.Set(m => m.Read, true);

                var updatedMessage = await _dbCollection
                                            .FindOneAndUpdateAsync(filter, update, new FindOneAndUpdateOptions<Entities.ContactMessage>
                                            {
                                                ReturnDocument = ReturnDocument.After
                                            });

                if (updatedMessage == null)
                {
                    return Result.NotFound<bool>("Message not found.");
                }

                return Result.Success(true);
            }
            catch (Exception)
            {
                return Result.Failed<bool>("Server error marking message as read.");
            }
        }
    }
}