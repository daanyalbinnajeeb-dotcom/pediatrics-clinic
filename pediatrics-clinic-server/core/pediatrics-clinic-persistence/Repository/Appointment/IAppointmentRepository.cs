namespace pediatrics_clinic_persistence.Repository.InsuranceProvider
{
    using System;
    using System.Linq.Expressions;
    using MongoDB.Driver;
    using pediatrics_clinic_contracts.Models;
    using pediatrics_clinic_persistence.Common.Repository;
    using pediatrics_clinic_persistence.Entities;

    public interface IAppointmentRepository : IRepository<Entities.Appointment>
    {
        Task<bool> DeleteByIdAsync(string id);
        Task<Appointment?> FindOneAndUpdateAsync(Expression<Func<Appointment, bool>> filter,
                                                   UpdateDefinition<Appointment> updateDefinition,
                                                   FindOneAndUpdateOptions<Appointment> options);
        Task<int> CountTodaysTask();
        Task<List<Appointment>> GetAppointmentsByStatusAsync(int limit, string status = "scheduled");
        Task<List<Appointment>> GetAppointmentsAsync();
        Task<List<Appointment>> GetAppointmentsByProviderIdAsync(string providerId);
    }
}