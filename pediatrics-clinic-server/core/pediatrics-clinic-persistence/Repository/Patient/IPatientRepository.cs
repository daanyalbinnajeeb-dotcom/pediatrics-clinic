using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using pediatrics_clinic_persistence.Common.Repository;

namespace pediatrics_clinic_persistence.Repository.Patient
{
    public interface IPatientRepository : IRepository<Entities.Patient>
    {
        Task<Entities.Patient> GetPatientByUserIdAsync(string userId);
        Task<bool> DeleteByIdAsync(string id);
        Task<List<Entities.Patient>> GetAllWithUserAndProviderAsync();
    }
}