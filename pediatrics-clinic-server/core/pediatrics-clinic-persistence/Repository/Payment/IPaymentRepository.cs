namespace pediatrics_clinic_persistence.Repository.InsuranceProvider
{
    using System;
    using System.Linq.Expressions;
    using MongoDB.Driver;
    using pediatrics_clinic_contracts.Models;
    using pediatrics_clinic_persistence.Common.Repository;
    using pediatrics_clinic_persistence.Entities;

    public interface IPaymentRepository : IRepository<Entities.Payment>
    {
        Task<int> CountPendingPayments();
    }
}