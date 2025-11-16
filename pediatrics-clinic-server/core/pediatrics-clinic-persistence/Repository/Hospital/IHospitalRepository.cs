using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using pediatrics_clinic_contracts.Models;
using pediatrics_clinic_persistence.Common.Repository;

namespace pediatrics_clinic_persistence.Repository.Patient
{
    public interface IHospitalRepository : IRepository<Entities.Hospital>
    {
        Task<Result<bool>> IsHospitalExistsWithNameAsync(string name);
    }
}