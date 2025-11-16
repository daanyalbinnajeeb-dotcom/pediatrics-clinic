namespace pediatrics_clinic_persistence.Repository.ContactMessage
{
    using pediatrics_clinic_contracts.Models;
    using pediatrics_clinic_persistence.Common.Repository;
    using pediatrics_clinic_persistence.Entities;

    public interface IContactMessageRepository : IRepository<ContactMessage>
    {
        Task<Result<bool>> MarkAsReadAsync(string id);
    }
}