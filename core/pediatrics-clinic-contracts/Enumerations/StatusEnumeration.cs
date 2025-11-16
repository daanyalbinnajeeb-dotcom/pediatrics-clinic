namespace pediatrics_clinic_contracts.Enumerations
{
    public class StatusEnumeration : Enumeration<int>
    {
        public static readonly StatusEnumeration Scheduled = new StatusEnumeration(1, "scheduled");
        public static readonly StatusEnumeration Completed = new StatusEnumeration(2, "completed");
        public static readonly StatusEnumeration Canceled = new StatusEnumeration(3, "canceled");
        public static readonly StatusEnumeration Confirmed = new StatusEnumeration(4, "confirmed");
        public static readonly StatusEnumeration Pending = new StatusEnumeration(5, "pending");
        private StatusEnumeration(int id, string name) : base(id, name)
        {

        }
        public StatusEnumeration()
        {
            
        }
    }
}