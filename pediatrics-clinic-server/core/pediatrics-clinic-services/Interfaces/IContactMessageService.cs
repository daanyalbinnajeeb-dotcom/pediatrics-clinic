using pediatrics_clinic_contracts.Models;
using pediatrics_clinic_contracts.Models.Request;
using pediatrics_clinic_contracts.Models.Response;
using pediatrics_clinic_persistence.Entities;

namespace pediatrics_clinic_services.Interfaces
{
    public interface IContactMessageService
    {
        Task<Result<BaseReponse>> CreateNewContactMessage(CreateContactMessageRequestDto requestDto);
        Task<Result<List<ContactMessage>>> GetAllContactMessage();
        Task<Result<BaseReponse>> MarkContactMessageRead(string id);
    }
}