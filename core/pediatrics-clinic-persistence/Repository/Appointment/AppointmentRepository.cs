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

    public class AppointmentRepository(IMongoClient client, IMongoDbSettings mongoDbSettings) : Repository<Entities.Appointment>(client, mongoDbSettings), IAppointmentRepository
    {
        public async Task<bool> DeleteByIdAsync(string id)
        {
            try
            {
                return await _dbCollection.DeleteOneAsync(x => x.Id == id).ContinueWith(task =>
                {
                    if (task.IsFaulted)
                    {
                        throw new InvalidOperationException($"Error deleting appointment with Id '{id}': {task.Exception?.Message}");
                    }
                    return task.Result.DeletedCount > 0;
                });
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException($"Error deleting appointment with Id '{id}': {ex.Message}", ex);
            }
        }

        public async Task<Appointment?> FindOneAndUpdateAsync(Expression<Func<Appointment, bool>> filter,
                                                   UpdateDefinition<Appointment> updateDefinition,
                                                   FindOneAndUpdateOptions<Appointment> options)
        {
            try
            {
                return await _dbCollection.FindOneAndUpdateAsync(filter, updateDefinition, options);
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException($"Error updating appointment: {ex.Message}", ex);
            }
        }

        public async Task<int> CountTodaysTask()
        {
            try
            {
                var today = DateTime.Today;
                var tomorrow = today.AddDays(1);

                var filter = Builders<Appointment>.Filter.And(
                    Builders<Appointment>.Filter.Gte(a => a.Date, today),
                    Builders<Appointment>.Filter.Lt(a => a.Date, tomorrow),
                    Builders<Appointment>.Filter.Eq(a => a.Status, StatusEnumeration.Scheduled.Name)
                );

                return (int)await _dbCollection.CountDocumentsAsync(filter);
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException($"Error updating appointment: {ex.Message}", ex);
            }
        }

        public async Task<List<Appointment>> GetAppointmentsByStatusAsync(int limit, string status = "scheduled")
        {
            var filter = Builders<Appointment>.Filter.Eq(a => a.Status, status);
            var sort = Builders<Appointment>.Sort.Ascending(a => a.Date);

            var appointments = await _dbCollection
                .Find(filter)
                .Sort(sort)
                .Limit(limit)
                .ToListAsync();

            return appointments;
        }

        public async Task<List<Appointment>> GetAppointmentsAsync()
        {
            var appointments = await _dbCollection
            .Find(FilterDefinition<Appointment>.Empty)
            .SortByDescending(a => a.Date)
            .ToListAsync();

            foreach (var appointment in appointments)
            {
                if (!string.IsNullOrEmpty(appointment.PatientId))
                {
                    var patient = await _db.GetCollection<Patient>(mongoDbSettings.Collections.Patient).Find(p => p.Id == appointment.PatientId).FirstOrDefaultAsync();
                    if (patient != null)
                    {
                        appointment.Patient = patient;
                        if (!string.IsNullOrEmpty(patient.UserId))
                        {
                            var user = await _db.GetCollection<User>(mongoDbSettings.Collections.User).Find(u => u.Id == patient.UserId).FirstOrDefaultAsync();
                            patient.User = user;
                        }
                    }
                }

                if (!string.IsNullOrEmpty(appointment.ProviderId))
                {
                    var provider = await _db.GetCollection<User>(mongoDbSettings.Collections.User).Find(u => u.Id == appointment.ProviderId).FirstOrDefaultAsync();
                    appointment.Provider = provider;
                }
            }

            return appointments;
        }

        public async Task<List<Appointment>> GetAppointmentsByProviderIdAsync(string providerId)
        {
            var filter = Builders<Appointment>.Filter.Eq(a => a.ProviderId, providerId);
            var appointments = await _dbCollection.Find(filter)
                .SortBy(a => a.Date)
                .ToListAsync();

            return appointments;
        }
    }
}
