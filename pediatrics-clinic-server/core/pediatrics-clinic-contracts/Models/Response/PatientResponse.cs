using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using pediatrics_clinic_contracts.Models.Request;

namespace pediatrics_clinic_contracts.Models.Response
{
    public class PatientResponse : BaseReponse
    {
        required public UserResponse User { get; set; }
        required public string PatientId { get; set; }
    }

    public class PopulatedPatientResponse
    {
        public string UserName { get; set; }
        public string Email { get; set; }
        public string Role { get; set; }
        public string? AssignedProviderId { get; set; }
        public PersonalInfoDto PersonalInfo { get; set; }

        public InsuranceInfoDto InsuranceInfo { get; set; }

        public MedicalHistoryDto MedicalHistory { get; set; }

        public virtual string FullName => $"{PersonalInfo.FirstName} {PersonalInfo.LastName}";
    }
}