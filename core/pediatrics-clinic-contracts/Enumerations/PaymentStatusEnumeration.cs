namespace pediatrics_clinic_contracts.Enumerations
{
    public class PaymentStatusEnumeration : Enumeration<int>
    {
        public static readonly PaymentStatusEnumeration Paid = new PaymentStatusEnumeration(1, "Paid");
        public static readonly PaymentStatusEnumeration Pending = new PaymentStatusEnumeration(2, "Pending");
        public static readonly PaymentStatusEnumeration Failed = new PaymentStatusEnumeration(3, "Failed");
        private PaymentStatusEnumeration(int id, string name) : base(id, name)
        {

        }
        public PaymentStatusEnumeration()
        {
            
        }
    }
}