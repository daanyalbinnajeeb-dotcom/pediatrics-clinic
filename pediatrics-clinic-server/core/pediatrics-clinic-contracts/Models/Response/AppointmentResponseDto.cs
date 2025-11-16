using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using pediatrics_clinic_contracts.Enumerations;

namespace pediatrics_clinic_contracts.Models.Response
{
    public class AppointmentResponseDto : BaseReponse
    {

        public string Id { get; set; }
        public string PatientId { get; set; }

        public string ProviderId { get; set; }
        public DateTime Date { get; set; }

        public string AppointmentType { get; set; } = "General Checkup";

        public string? Reason { get; set; }

        public string? Notes { get; set; }
        public string Status { get; set; } = StatusEnumeration.Scheduled.Name;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
    }
}