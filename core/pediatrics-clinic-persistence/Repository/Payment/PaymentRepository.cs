namespace pediatrics_clinic_persistence.Repository.InsuranceProvider
{
    using System.Collections.Generic;
    using System.Linq.Expressions;
    using System.Threading.Tasks;
    using MongoDB.Driver;
    using pediatrics_clinic_contracts.Enumerations;
    using pediatrics_clinic_contracts.Interfaces;
    using pediatrics_clinic_persistence.Common.Repository;
    using pediatrics_clinic_persistence.Entities;

    public class PaymentRepository(IMongoClient client, IMongoDbSettings mongoDbSettings) : Repository<Entities.Payment>(client, mongoDbSettings), IPaymentRepository
    {
        public async Task<int> CountPendingPayments()
        {
            try
            {
                var today = DateTime.Today;
                var tomorrow = today.AddDays(1);

                var filter = Builders<Payment>.Filter.And(
                    Builders<Payment>.Filter.Eq(a => a.Status, PaymentStatusEnumeration.Pending.Name)
                );

                return (int)await _dbCollection.CountDocumentsAsync(filter);
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException($"Error updating appointment: {ex.Message}", ex);
            }
        }
    }
}