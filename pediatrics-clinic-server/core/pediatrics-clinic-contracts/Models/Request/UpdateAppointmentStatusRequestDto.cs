using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace pediatrics_clinic_contracts.Models.Request
{
    public class UpdateAppointmentStatusRequestDto
    {
        required public string Status { get; set; }
    }
}