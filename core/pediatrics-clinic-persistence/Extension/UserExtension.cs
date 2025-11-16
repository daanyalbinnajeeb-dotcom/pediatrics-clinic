using pediatrics_clinic_persistence.Entities;

namespace pediatrics_clinic_persistence.Extension
{
    public static class UserExtension
    {
        public static bool MatchPassword(this User user, string password)
        {
            return user.Password == password;
        }
    }
}