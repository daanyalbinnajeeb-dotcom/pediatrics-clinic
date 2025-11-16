using pediatrics_clinic_contracts.Models;
using pediatrics_clinic_contracts.Models.Request;
using pediatrics_clinic_contracts.Models.Response;
using pediatrics_clinic_persistence.Entities;

namespace pediatrics_clinic_services.Interfaces
{
    public interface IPaymentService
    {
        Task<Result<Payment>> CreateAsync(CreatePaymentRequestDto requestDto);
        Task<Result<List<Payment>>> GetAllPaymentsAsync();
    }
}