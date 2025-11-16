using Microsoft.Extensions.Logging;
using pediatrics_clinic_contracts.Models;
using pediatrics_clinic_contracts.Models.Request;
using pediatrics_clinic_contracts.Models.Response;
using pediatrics_clinic_persistence.Entities;
using pediatrics_clinic_persistence.Repository.MedicalRecord;
using pediatrics_clinic_services.Interfaces;

namespace pediatrics_clinic_services.Services
{
    public class MedicalRecordService(ILogger<MedicalRecordService> _logger, IMedicalRecordRepository medicalRecordRepository) : IMedicalRecordService
    {
        public async Task<Result<MedicalRecord>> CreateAsync(CreateMedicalRecordRequestDto requestDto)
        {
            try
            {
                MedicalRecord medicalRecord = await medicalRecordRepository.InsertAsync(new MedicalRecord
                {
                    PatientId = requestDto.PatientId,
                    Doctor = requestDto.Doctor,
                    Details = requestDto.Details,
                    Date = requestDto.Date,
                });

                return Result.Success<MedicalRecord>(medicalRecord);
            }
            catch (System.Exception ex)
            {
                _logger.LogError(ex, "Error creating hospital");
                return Result.Failed<MedicalRecord>("An error occurred while creating the hospital.");
            }
        }

        public async Task<Result<BaseReponse>> DeleteById(string id)
        {
            try
            {
                bool response = await medicalRecordRepository.DeleteAsync(id);
                if (response)
                {
                    return Result.Success(new BaseReponse { Message = "Medical record deleted successfully." });
                }

                return Result.NotFound<BaseReponse>("Medical record not found.");
            }
            catch (System.Exception)
            {
                _logger.LogError("Error deleting medical record");
                return Result.Failed<BaseReponse>("An error occurred while deleting the medical record.");
            }
        }

        public async Task<Result<List<MedicalRecord>>> GetAll()
        {
            try
            {
                List<MedicalRecord> medicalRecords = (await medicalRecordRepository.GetAllAsync()).ToList();
                return Result.Success(medicalRecords);
            }
            catch (System.Exception)
            {
                _logger.LogError("Error fetching all medical records");
                return Result.Failed<List<MedicalRecord>>("An error occurred while fetching medical records.");
            }
        }

        public async Task<Result<MedicalRecord>> GetById(string id)
        {
            try
            {
                MedicalRecord? medicalRecords = await medicalRecordRepository.GetByIdAsync(id);
                if (medicalRecords == null)
                {
                    return Result.NotFound<MedicalRecord>("Medical record not found.");
                }
                return Result.Success(medicalRecords);
            }
            catch (System.Exception)
            {
                _logger.LogError("Error fetching all medical records");
                return Result.Failed<MedicalRecord>("An error occurred while fetching medical records.");
            }
        }

        public async Task<Result<MedicalRecord>> UpdateMedicalRecordAsync(string id, UpdateMedicalRecordRequestDto dto)
        {
            var validationResult = dto.Validate();
            if (!validationResult.IsSuccess)
                return Result.BadRequest<MedicalRecord>(validationResult.ErrorMessage);

            return await medicalRecordRepository.UpdateMedicalRecordAsync(id, dto);
        }
    }
}