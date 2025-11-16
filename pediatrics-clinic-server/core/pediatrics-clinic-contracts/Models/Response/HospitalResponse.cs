using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace pediatrics_clinic_contracts.Models.Response
{
    public class HospitalResponse : BaseReponse
    {
        required public string Id { get; set; }
        required public string Name { get; set; }

        required public string Address { get; set; }

        public string? Phone { get; set; }

        public string? Email { get; set; }
    }
}