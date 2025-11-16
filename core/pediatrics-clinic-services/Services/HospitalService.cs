using Microsoft.Extensions.Logging;
using pediatrics_clinic_contracts.Models;
using pediatrics_clinic_contracts.Models.Request;
using pediatrics_clinic_contracts.Models.Response;
using pediatrics_clinic_persistence.Entities;
using pediatrics_clinic_persistence.Repository.Patient;
using pediatrics_clinic_services.Interfaces;

namespace pediatrics_clinic_services.Services
{
    public class HospitalService(ILogger<HospitalService> _logger, IHospitalRepository _hospitalRepository) : IHospitalService
    {
        public async Task<Result<HospitalResponse>> CreateHospitalAsync(CreateHospitalRequestDto requestDto)
        {
            try
            {
                Result<bool> validationResult = requestDto.Validate();
                if (validationResult.IsFailure)
                {
                    return Result.BadRequest<HospitalResponse>(validationResult.ErrorMessage);
                }

                Result<bool> alreadyExsits = await _hospitalRepository.IsHospitalExistsWithNameAsync(requestDto.Name);

                if (alreadyExsits.IsSuccess && alreadyExsits.Data)
                {
                    return Result.Failed<HospitalResponse>("Hospital with this name already exists.");
                }

                Hospital hospital = await _hospitalRepository.InsertAsync(new Hospital
                {
                    Name = requestDto.Name,
                    Address = requestDto.Address,
                    Phone = requestDto.Phone,
                    Email = requestDto.Email
                });

                return Result.Success<HospitalResponse>(new HospitalResponse
                {
                    Id = hospital.Id,
                    Name = hospital.Name,
                    Address = hospital.Address,
                    Phone = hospital.Phone,
                    Email = hospital.Email,
                    Message = "Hospital created successfully"
                });
            }
            catch (System.Exception ex)
            {
                _logger.LogError(ex, "Error creating hospital");
                return Result.Failed<HospitalResponse>("An error occurred while creating the hospital.");
            }
        }

        public async Task<Result<List<HospitalResponse>>> GetHospitals()
        {
            try
            {
                var hospitals = await _hospitalRepository.GetAllAsync();
                List<HospitalResponse> hospitalResponses = hospitals.Select(hospital => new HospitalResponse
                {
                    Id = hospital.Id,
                    Name = hospital.Name,
                    Address = hospital.Address,
                    Phone = hospital.Phone,
                    Email = hospital.Email,
                    Message = "Hospital fetched successfully"
                }).ToList();
    
                return Result.Success(hospitalResponses);
            }
            catch (System.Exception ex)
            {
                _logger.LogError(ex, "Error fetching hospitals");
                return Result.Failed<List<HospitalResponse>>("An error occurred while fetching the hospitals.");
            }
        }
    }
}