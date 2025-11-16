using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace pediatrics_clinic_contracts.Models.Response
{
    public class DashboardSummaryResponseDto
    {
        public int PendingTasksCount { get; set; }
        public int TodaysAppointmentsCount { get; set; }
        public int PendingPaymentsCount { get; set; }
        public int InventoryAlertsCount { get; set; }
    }
}