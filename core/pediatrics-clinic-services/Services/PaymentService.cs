using Microsoft.Extensions.Logging;
using MongoDB.Driver;
using pediatrics_clinic_contracts.Models;
using pediatrics_clinic_contracts.Models.Request;
using pediatrics_clinic_contracts.Models.Response;
using pediatrics_clinic_persistence.Entities;
using pediatrics_clinic_persistence.Repository.InsuranceProvider;
using pediatrics_clinic_services.Interfaces;
namespace pediatrics_clinic_services.Services
{
    public class PaymenttService(ILogger<PaymenttService> _logger, IPaymentRepository paymentRepository) : IPaymentService
    {
        public async Task<Result<Payment>> CreateAsync(CreatePaymentRequestDto requestDto)
        {
           try
            {
                Result<bool> validationResult = requestDto.Validate();
                if (validationResult.IsFailure)
                {
                    return Result.BadRequest<Payment>(validationResult.ErrorMessage);
                }

                Payment payment = await paymentRepository.InsertAsync(new Payment
                {
                    PatientId = requestDto.PatientId,
                    Date = requestDto.Date,
                    Description = requestDto.Description,
                    Amount = requestDto.Amount,
                    InvoiceNumber = requestDto.InvoiceNumber,
                    Status = requestDto.Status,
                    Method = requestDto.Method
                });

                return Result.Success(payment);
            }
            catch (System.Exception ex)
            {
                _logger.LogError(ex, "Error creating payment");
                return Result.Failed<Payment>("An error occurred while creating the payment.");
            }
        }

        public async Task<Result<List<Payment>>> GetAllPaymentsAsync()
        {
            try
            {
                var payments = await paymentRepository.GetAllAsync();
                return Result.Success(payments.ToList());
            }
            catch (System.Exception ex)
            {
                _logger.LogError(ex, "Error fetching payments");
                return Result.Failed<List<Payment>>("An error occurred while fetching payments.");
            }
        }
    }
}