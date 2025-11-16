using pediatrics_clinic_contracts.Models;
using pediatrics_clinic_contracts.Models.Request;
using pediatrics_clinic_persistence.Common.Repository;

namespace pediatrics_clinic_persistence.Repository.MedicalRecord
{
    public interface IMedicalRecordRepository : IRepository<Entities.MedicalRecord>
    {
        Task<bool> DeleteAsync(string id);
        Task<Result<Entities.MedicalRecord>> UpdateMedicalRecordAsync(string id, UpdateMedicalRecordRequestDto dto);
    }
}