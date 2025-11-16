using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using pediatrics_clinic_contracts.Enumerations;

namespace pediatrics_clinic_contracts.Models.Request
{
    public class CreateAppointmentRequestDto
    {
        required public string PatientId { get; set; }

        required public string ProviderId { get; set; }

        required public DateTime Date { get; set; }

        required public string Reason { get; set; }

        public string AppointmentType { get; set; } = "General Checkup";

        public string? Notes { get; set; } = string.Empty;

        public string Status { get; set; } = StatusEnumeration.Scheduled.Name;

        public virtual Result<bool> Validate()
        {
            if (string.IsNullOrWhiteSpace(PatientId))
                return Result.BadRequest<bool>("PatientId is required.");

            if (string.IsNullOrWhiteSpace(ProviderId))
                return Result.BadRequest<bool>("ProviderId is required.");

            if (Date == default)
                return Result.BadRequest<bool>("Date is required.");

            if (string.IsNullOrWhiteSpace(Reason))
                return Result.BadRequest<bool>("Reason is required.");

            return Result.Success(true);
        }
    }
}