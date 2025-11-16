using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace pediatrics_clinic_contracts.Models.Response
{
    public class ProviderAppointmentDto
    {
        required public string Id { get; set; }
        required public string PatientId { get; set; }
        required public string PatientName { get; set; }
        required public DateTime AppointmentDateTime { get; set; }
        required public string AppointmentType { get; set; }
        required public string Status { get; set; }
        required public string Reason { get; set; }
        required public string Notes { get; set; }
    }
}