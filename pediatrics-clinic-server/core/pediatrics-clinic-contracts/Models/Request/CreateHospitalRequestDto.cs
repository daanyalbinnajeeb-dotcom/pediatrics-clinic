using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace pediatrics_clinic_contracts.Models.Request
{
    public class CreateHospitalRequestDto
    {
        required public string Name { get; set; }

        required public string Address { get; set; }

        public string? Phone { get; set; }

        public string? Email { get; set; }

        public virtual Result<bool> Validate()
        {
            if (string.IsNullOrWhiteSpace(Name))
            {
                return Result.BadRequest<bool>("Hospital name is required.");
            }

            if (string.IsNullOrWhiteSpace(Address))
            {
                return Result.BadRequest<bool>("Hospital address is required.");
            }

            return Result.Success(true);
        }
    }
}