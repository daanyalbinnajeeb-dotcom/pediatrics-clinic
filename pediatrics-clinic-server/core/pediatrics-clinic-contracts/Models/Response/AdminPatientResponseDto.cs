using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace pediatrics_clinic_contracts.Models.Response
{
    public class AdminPatientResponseDto
    {
        required public string Id { get; set; }
        public string FirstName { get; set; } = "Unknown";
        public string LastName { get; set; } = "Patient";
        public string Email { get; set; } = "No email";
        public string DateOfBirth { get; set; } = "1990-01-01";
        public string LastVisit { get; set; } = "2024-01-01"; // Placeholder
        public string Status { get; set; } = "Active"; // Placeholder
        public string Phone { get; set; } = "No phone";
        public string AssignedProvider { get; set; } = "No provider assigned";
    }
}