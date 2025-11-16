using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using pediatrics_clinic_contracts.Models;
using pediatrics_clinic_contracts.Models.Request;
using pediatrics_clinic_contracts.Models.Response;
using pediatrics_clinic_persistence.Entities;

namespace pediatrics_clinic_services.Interfaces
{
    public interface IMedicalRecordService
    {
        Task<Result<MedicalRecord>> CreateAsync(CreateMedicalRecordRequestDto requestDto);
        Task<Result<List<MedicalRecord>>> GetAll();
        Task<Result<MedicalRecord>> GetById(string id);
        Task<Result<BaseReponse>> DeleteById(string id);
        Task<Result<MedicalRecord>> UpdateMedicalRecordAsync(string id, UpdateMedicalRecordRequestDto dto);
    }
}