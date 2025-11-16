using Microsoft.Extensions.Logging;
using pediatrics_clinic_contracts.Models;
using pediatrics_clinic_contracts.Models.Request;
using pediatrics_clinic_contracts.Models.Response;
using pediatrics_clinic_persistence.Entities;
using pediatrics_clinic_persistence.Repository.ContactMessage;
using pediatrics_clinic_persistence.Repository.Patient;
using pediatrics_clinic_services.Interfaces;

namespace pediatrics_clinic_services.Services
{
    public class ContactMessageService(ILogger<ContactMessageService> _logger, IContactMessageRepository _contactMessageRepository) : IContactMessageService
    {
        public async Task<Result<BaseReponse>> CreateNewContactMessage(CreateContactMessageRequestDto requestDto)
        {
            try
            {
                Result<bool> validationResult = requestDto.Validate();
                if (validationResult.IsFailure)
                {
                    return Result.BadRequest<BaseReponse>(validationResult.ErrorMessage);
                }

                ContactMessage contactMessage = await _contactMessageRepository.InsertAsync(new ContactMessage
                {
                    Name = requestDto.Name,
                    Subject = requestDto.Subject ?? string.Empty,
                    Message = requestDto.Message,
                    Email = requestDto.Email
                });

                return Result.Success(new BaseReponse { Message = "Contact form submitted successfully!" });
            }
            catch (System.Exception ex)
            {
                _logger.LogError(ex, "Error creating contact message");
                return Result.Failed<BaseReponse>("An Error creating contact message.");
            }
        }

        public async Task<Result<List<ContactMessage>>> GetAllContactMessage()
        {
            try
            {
                List<ContactMessage> contactMessages = (await _contactMessageRepository.GetAllAsync()).OrderBy(x => x.CreatedAt).ToList();
                return Result.Success(contactMessages);
            }
            catch (System.Exception)
            {
                _logger.LogError("Error fetching contact messages");
                return Result.Failed<List<ContactMessage>>("An Error fetching contact messages.");
            }
        }

        public async Task<Result<BaseReponse>> MarkContactMessageRead(string id)
        {
            try
            {
                Result<bool> result = await _contactMessageRepository.MarkAsReadAsync(id);
                if (result.IsFailure)
                {
                    return Result.Failed<BaseReponse>(result.ErrorMessage);
                }
                return Result.Success(new BaseReponse { Message = "Contact message marked as read successfully!" });
            }
            catch (System.Exception)
            {
                _logger.LogError("Error marking contact message as read");
                return Result.Failed<BaseReponse>("An Error marking contact message as read.");
            }
        }
    }
}