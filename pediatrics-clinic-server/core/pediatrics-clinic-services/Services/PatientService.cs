using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using pediatrics_clinic_contracts.Enumerations;
using pediatrics_clinic_contracts.Models;
using pediatrics_clinic_contracts.Models.Request;
using pediatrics_clinic_contracts.Models.Response;
using pediatrics_clinic_persistence.Entities;
using pediatrics_clinic_persistence.Repository.Patient;
using pediatrics_clinic_persistence.Repository.User;
using pediatrics_clinic_services.Interfaces;

namespace pediatrics_clinic_services.Services
{
    public class PatientService(ILogger<PatientService> _logger, IJwtService _jwtService, IUserRepository _userRepository, IPatientRepository _patientRepository) : IPatientService
    {
        public async Task<List<AdminPatientResponseDto>> GetAllPatientsAsync()
        {
            var patients = await _patientRepository.GetAllWithUserAndProviderAsync();

            return patients.Select(p =>
            {
                var personal = p.PersonalInfo ?? new PersonalInfo();
                var user = p.User ?? new User();
                var provider = p.AssignedProvider;

                var firstName = personal.FirstName ?? user.FirstName ?? "Unknown";
                var lastName = personal.LastName ?? user.LastName ?? "Patient";
                var email = user.Email ?? "No email";
                var dob = personal.DateOfBirth.HasValue ? personal.DateOfBirth.Value.ToString("yyyy-MM-dd") : "1990-01-01";
                var phone = personal.ContactNumber ?? "No phone";
                var providerName = provider != null
                    ? $"{provider.FirstName} {provider.LastName}".Trim()
                    : "No provider assigned";

                return new AdminPatientResponseDto
                {
                    Id = p.Id,
                    FirstName = firstName,
                    LastName = lastName,
                    Email = email,
                    DateOfBirth = dob,
                    LastVisit = "2024-01-01", // Placeholder
                    Status = "Active", // Placeholder
                    Phone = phone,
                    AssignedProvider = providerName
                };
            }).ToList();
        }
        public async Task<Result<NewPatientCreateResponse>> CreatePatientAsync(RegisterPatientRequestDto requestDto)
        {
            try
            {
                // 1. Check if user already exists
                var existingUser = await _userRepository.GetUserByEmailIdAsync(requestDto.Email);
                if (existingUser != null)
                {
                    return Result.BadRequest<NewPatientCreateResponse>("User with this email already exists.");
                }

                // 2. Create User
                string newUserId = Guid.NewGuid().ToString();
                string role = requestDto.Role ?? RoleEnumeration.Patient.ToString();
                string token = _jwtService.GenerateJwtToken(newUserId, role);
                User user = new User
                {
                    Id = newUserId,
                    Username = requestDto.Username,
                    Email = requestDto.Email,
                    Password = requestDto.Password, // if hashing manually
                    Role = role,
                    Tokens = new List<AuthToken>()
                    {
                        new AuthToken
                    {
                            Token = token
                        }
                        }
                };

                await _userRepository.InsertAsync(user);

                // 3. Create Patient Profile
                var patient = new Patient
                {
                    UserId = user.Id,
                    PersonalInfo = new PersonalInfo
                    {
                        FirstName = requestDto.PersonalInfo.FirstName,
                        LastName = requestDto.PersonalInfo.LastName,
                        DateOfBirth = requestDto.PersonalInfo.DateOfBirth,
                        Gender = requestDto.PersonalInfo.Gender,
                        ContactNumber = requestDto.PersonalInfo.ContactNumber,
                        Address = requestDto.PersonalInfo.Address
                    },
                    MedicalHistory = new MedicalHistory
                    {
                        Conditions = requestDto.MedicalHistory.Conditions,
                        Medications = requestDto.MedicalHistory.Medications,
                        Allergies = requestDto.MedicalHistory.Allergies
                    },
                    InsuranceInfo = new InsuranceInfo
                    {
                        Provider = requestDto.InsuranceInfo.Provider,
                        PolicyNumber = requestDto.InsuranceInfo.PolicyNumber,
                        ValidTill = requestDto.InsuranceInfo.ValidTill
                    }
                };

                Patient newPatient = await _patientRepository.InsertAsync(patient);

                // 5. Return response
                return Result.Success<NewPatientCreateResponse>(new NewPatientCreateResponse
                {
                    Message = "Patient registered successfully",
                    User = new UserResponse
                    {
                        Id = user.Id,
                        UserName = user.Username,
                        Email = user.Email,
                        Role = user.Role
                    },
                    PatientId = newPatient.Id,
                    Token = token
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error during patient registration.");
                return Result.Failed<NewPatientCreateResponse>("Server error during patient registration.");
            }
        }

        public async Task<Result<List<PopulatedPatientResponse>>> GetPatients()
        {
            try
            {
                List<Patient> patients = (await _patientRepository.GetAllAsync()).ToList();
                List<string> userIds = patients.Select(p => p.UserId).Distinct().ToList();
                List<User> users = await _userRepository.GetByIdsAsync(userIds);

                List<PopulatedPatientResponse> PatientResponse = patients.Select(p => new PopulatedPatientResponse
                {
                    UserName = users.FirstOrDefault(u => u.Id == p.UserId)?.Username ?? "Unknown",
                    Email = users.FirstOrDefault(u => u.Id == p.UserId)?.Email ?? "No email provided",
                    Role = users.FirstOrDefault(u => u.Id == p.UserId)?.Role ?? "Patient",
                    AssignedProviderId = p.AssignedProviderId,
                    PersonalInfo = new PersonalInfoDto
                    {
                        FirstName = p.PersonalInfo.FirstName,
                        LastName = p.PersonalInfo.LastName,
                        DateOfBirth = p.PersonalInfo.DateOfBirth
                    },
                    InsuranceInfo = new InsuranceInfoDto
                    {
                        Provider = p.InsuranceInfo.Provider,
                        PolicyNumber = p.InsuranceInfo.PolicyNumber,
                        ValidTill = p.InsuranceInfo.ValidTill
                    },
                    MedicalHistory = new MedicalHistoryDto
                    {
                        Conditions = p.MedicalHistory.Conditions,
                        Medications = p.MedicalHistory.Medications,
                        Allergies = p.MedicalHistory.Allergies
                    }
                }).ToList();

                return Result.Success(PatientResponse);
            }
            catch (System.Exception ex)
            {
                _logger.LogError(ex, "Error during patient registration.");
                return Result.Failed<List<PopulatedPatientResponse>>("Server error during patient registration.");
            }
        }
        public async Task<Result<List<FormattePatientResponse>>> GetAllFormattedPatients()
        {
            try
            {
                List<Patient> patients = (await _patientRepository.GetAllAsync()).ToList();
                List<string> userIds = patients.Select(p => p.UserId).Distinct().ToList();
                List<User> users = await _userRepository.GetByIdsAsync(userIds);

                // TODO: Show email of user if not exists in patient info, else "No email provided"  
                List<FormattePatientResponse> PatientResponse = patients.Select(u => new FormattePatientResponse
                {
                    Id = u.Id,
                    FirstName = u.PersonalInfo?.FirstName ?? "Unknown",
                    LastName = u.PersonalInfo?.LastName ?? "Patient",
                    Email = users.FirstOrDefault(x => x.Id == u.UserId)?.Email ?? "No email provided",
                    Phone = u.PersonalInfo?.ContactNumber ?? "No phone provided",
                    DateOfBirth = u.PersonalInfo?.DateOfBirth?.ToString("yyyy-MM-dd") ?? "Not provided"
                }).ToList();

                return Result.Success(PatientResponse);
            }
            catch (System.Exception ex)
            {
                _logger.LogError(ex, "Error during patient registration.");
                return Result.Failed<List<FormattePatientResponse>>("Server error during patient registration.");
            }
        }

        public async Task<Result<PopulatedPatientResponse>> GetPatientById(string id)
        {
            try
            {
                Patient? patients = await _patientRepository.GetByIdAsync(id);
                if (patients == null)
                {
                    return Result.NotFound<PopulatedPatientResponse>("Patient not found.");
                }

                User? users = await _userRepository.GetByIdAsync(patients.UserId);

                if (users == null)
                {
                    return Result.NotFound<PopulatedPatientResponse>("User not found for the patient.");
                }
                var p = patients;
                PopulatedPatientResponse patientResponse = new PopulatedPatientResponse
                {
                    UserName = users.Username ?? "Unknown",
                    Email = users.Email ?? "No email provided",
                    Role = users.Role ?? "Patient",
                    AssignedProviderId = p.AssignedProviderId,
                    PersonalInfo = new PersonalInfoDto
                    {
                        FirstName = p.PersonalInfo.FirstName,
                        LastName = p.PersonalInfo.LastName,
                        DateOfBirth = p.PersonalInfo.DateOfBirth
                    },
                    InsuranceInfo = new InsuranceInfoDto
                    {
                        Provider = p.InsuranceInfo.Provider,
                        PolicyNumber = p.InsuranceInfo.PolicyNumber,
                        ValidTill = p.InsuranceInfo.ValidTill
                    },
                    MedicalHistory = new MedicalHistoryDto
                    {
                        Conditions = p.MedicalHistory.Conditions,
                        Medications = p.MedicalHistory.Medications,
                        Allergies = p.MedicalHistory.Allergies
                    }
                };

                return Result.Success(patientResponse);
            }
            catch (System.Exception ex)
            {
                _logger.LogError(ex, "Error during patient registration.");
                return Result.Failed<PopulatedPatientResponse>("Server error during patient registration.");
            }
        }

        public async Task<Result<PopulatedPatientResponse>> GetPatientByUserId(string userId)
        {
            try
            {
                Patient? patients = await _patientRepository.GetPatientByUserIdAsync(userId);
                if (patients == null)
                {
                    return Result.NotFound<PopulatedPatientResponse>("Patient not found.");
                }

                User? users = await _userRepository.GetByIdAsync(patients.UserId);

                if (users == null)
                {
                    return Result.NotFound<PopulatedPatientResponse>("User not found for the patient.");
                }
                var p = patients;
                PopulatedPatientResponse patientResponse = new PopulatedPatientResponse
                {
                    UserName = users.Username ?? "Unknown",
                    Email = users.Email ?? "No email provided",
                    Role = users.Role ?? "Patient",
                    AssignedProviderId = p.AssignedProviderId,
                    PersonalInfo = new PersonalInfoDto
                    {
                        FirstName = p.PersonalInfo.FirstName,
                        LastName = p.PersonalInfo.LastName,
                        DateOfBirth = p.PersonalInfo.DateOfBirth
                    },
                    InsuranceInfo = new InsuranceInfoDto
                    {
                        Provider = p.InsuranceInfo.Provider,
                        PolicyNumber = p.InsuranceInfo.PolicyNumber,
                        ValidTill = p.InsuranceInfo.ValidTill
                    },
                    MedicalHistory = new MedicalHistoryDto
                    {
                        Conditions = p.MedicalHistory.Conditions,
                        Medications = p.MedicalHistory.Medications,
                        Allergies = p.MedicalHistory.Allergies
                    }
                };

                return Result.Success(patientResponse);
            }
            catch (System.Exception ex)
            {
                _logger.LogError(ex, "Error during patient registration.");
                return Result.Failed<PopulatedPatientResponse>("Server error during patient registration.");
            }
        }

        public async Task<Result<BaseReponse>> DeletePatientById(string id)
        {
            try
            {
                Patient? patient = await _patientRepository.GetByIdAsync(id);
                if (patient == null)
                {
                    return Result.NotFound<BaseReponse>("Patient not found.");
                }

                // Delete the patient
                await _patientRepository.DeleteByIdAsync(id);

                // Optionally, delete the user associated with the patient
                if (!string.IsNullOrEmpty(patient.UserId))
                {
                    await _userRepository.DeleteAsync(patient.UserId);
                }

                return Result.Success(new BaseReponse { Message = "Patient deleted successfully." });
            }
            catch (System.Exception ex)
            {
                _logger.LogError(ex, "Error during patient deletion.");
                return Result.Failed<BaseReponse>("Server error during patient deletion.");
            }
        }
    }
}