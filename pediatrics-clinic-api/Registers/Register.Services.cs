using pediatrics_clinic_persistence.Repository.ContactMessage;
using pediatrics_clinic_persistence.Repository.InsuranceProvider;
using pediatrics_clinic_persistence.Repository.MedicalRecord;
using pediatrics_clinic_persistence.Repository.Patient;
using pediatrics_clinic_persistence.Repository.User;
using pediatrics_clinic_services.Common;
using pediatrics_clinic_services.Interfaces;
using pediatrics_clinic_services.Services;

namespace pediatrics_clinic_api.Registers
{
    public static partial class Register
    {
        public static IServiceCollection RegisterServices(this IServiceCollection services)
        {
            // Registering Repositories
            services.AddScoped<IUserRepository, UserRepository>();
            services.AddScoped<IPatientRepository, PatientRepository>();
            services.AddScoped<IHospitalRepository, HospitalRepository>();
            services.AddScoped<IContactMessageRepository, ContactMessageRepository>();
            services.AddScoped<IInsuranceProviderRepository, InsuranceProviderRepository>();
            services.AddScoped<IMedicalRecordRepository, MedicalRecordRepository>();
            services.AddScoped<IAppointmentRepository, AppointmentRepository>();
            services.AddScoped<IPaymentRepository, PaymentRepository>();

            // Registering Services
            services.AddSingleton<IJwtService, JwtService>();
            services.AddScoped<IUserService, UserService>();
            services.AddScoped<IPatientService, PatientService>();
            services.AddScoped<IHospitalService, HospitalService>();
            services.AddScoped<IContactMessageService, ContactMessageService>();
            services.AddScoped<IInsuranceProviderService, InsuranceProviderService>();
            services.AddScoped<IMedicalRecordService, MedicalRecordService>();
            services.AddScoped<IAppointmentService, AppointmentService>();
            services.AddScoped<IPaymentService, PaymenttService>();
            services.AddScoped<IAdminService, AdminService>();

            return services;
        }   
    }
}