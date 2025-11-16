namespace pediatrics_clinic_contracts.Enumerations
{
    public class RoleEnumeration : Enumeration<int>
    {
        public static readonly RoleEnumeration Admin = new RoleEnumeration(1, "admin");
        public static readonly RoleEnumeration Provider = new RoleEnumeration(2, "provider");
        public static readonly RoleEnumeration Patient = new RoleEnumeration(3, "patient");
        private RoleEnumeration(int id, string name) : base(id, name)
        {

        }
        public RoleEnumeration()
        {
            
        }
    }
}