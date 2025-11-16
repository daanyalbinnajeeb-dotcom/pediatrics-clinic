using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using pediatrics_clinic_contracts.Models;
using pediatrics_clinic_contracts.Models.Request;
using pediatrics_clinic_contracts.Models.Response;

namespace pediatrics_clinic_services.Interfaces
{
    public interface IHospitalService
    {
        Task<Result<HospitalResponse>> CreateHospitalAsync(CreateHospitalRequestDto requestDto);
        Task<Result<List<HospitalResponse>>> GetHospitals();
    }
}