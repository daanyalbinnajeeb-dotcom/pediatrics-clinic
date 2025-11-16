using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace pediatrics_clinic_contracts.Models.Request
{
    public class UpdateMedicalRecordRequestDto
    {
        public DateTime? Date { get; set; }

        public string? Details { get; set; }

        public string? Doctor { get; set; }

        public virtual Result<bool> Validate()
        {
            if (Date == null && string.IsNullOrWhiteSpace(Details) && string.IsNullOrWhiteSpace(Doctor))
            {
                return Result.BadRequest<bool>("At least one field must be provided to update.");
            }

            return Result.Success(true);
        }
    }
}