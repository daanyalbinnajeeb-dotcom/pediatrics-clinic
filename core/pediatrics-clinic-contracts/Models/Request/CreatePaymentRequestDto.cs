using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace pediatrics_clinic_contracts.Models.Request
{
    public class CreatePaymentRequestDto
    {
        required public string PatientId { get; set; }

        required public string Description { get; set; }

        required public double Amount { get; set; }

        public string? Status { get; set; } = "Pending"; // Optional, defaults to "Pending"

        public string? Method { get; set; }

        public string? InvoiceNumber { get; set; }

        public DateTime Date { get; set; } = DateTime.UtcNow;// Optional, will default in entity if not provided

        public virtual Result<bool> Validate()
        {
            if (string.IsNullOrWhiteSpace(PatientId))
                return Result.BadRequest<bool>("Patient ID is required.");

            if (string.IsNullOrWhiteSpace(Description))
                return Result.BadRequest<bool>("Description is required.");

            if (Amount <= 0)
                return Result.BadRequest<bool>("Amount must be greater than 0.");

            return Result.Success(true);
        }
    }
}