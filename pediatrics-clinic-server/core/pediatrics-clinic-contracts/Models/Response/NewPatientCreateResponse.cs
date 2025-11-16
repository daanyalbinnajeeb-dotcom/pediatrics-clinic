using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace pediatrics_clinic_contracts.Models.Response
{
    public class NewPatientCreateResponse : PatientResponse
    {
        required public string Token { get; set; }
    }
}