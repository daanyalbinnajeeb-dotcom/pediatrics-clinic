using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using pediatrics_clinic_contracts.Models;
using pediatrics_clinic_contracts.Models.Request;
using pediatrics_clinic_contracts.Models.Response;

namespace pediatrics_clinic_services.Interfaces
{
    public interface IPatientService
    {
        Task<Result<NewPatientCreateResponse>> CreatePatientAsync(RegisterPatientRequestDto requestDto);
        Task<Result<List<PopulatedPatientResponse>>> GetPatients();
        Task<Result<PopulatedPatientResponse>> GetPatientByUserId(string userId);
        Task<Result<List<FormattePatientResponse>>> GetAllFormattedPatients();
        Task<Result<PopulatedPatientResponse>> GetPatientById(string id);
        Task<Result<BaseReponse>> DeletePatientById(string id);
        Task<List<AdminPatientResponseDto>> GetAllPatientsAsync();
    }
}