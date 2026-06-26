using Assignment.Server.DTOs.Common;
using Assignment.Server.DTOs.Customer;
using Assignment.Server.Entities;
using Assignment.Server.Repositories.Interfaces;
using Assignment.Server.Services.Interfaces;
using Assignment.Server.Validators;
using System.Text.Json;

namespace Assignment.Server.Services
{
    public class CustomerIngestionService : ICustomerIngestionService
    {
        private readonly ICustomerRepository _customerRepository;
        private readonly ICustomerValidator _customerValidator;

        public CustomerIngestionService(
            ICustomerRepository customerRepository,
            ICustomerValidator customerValidator)
        {
            _customerRepository = customerRepository;
            _customerValidator = customerValidator;
        }

        public async Task<(bool Success, object Response, int StatusCode)> IngestAsync(CustomerRequestDto request)
        {
            var validationResult = _customerValidator.Validate(request);

            var logId = Guid.NewGuid();

            var rawPayload = JsonSerializer.Serialize(request);

            // Validation Failed
            if (!validationResult.IsValid)
            {
                var customerLog = new CustomerLogEntity
                {
                    LogId = logId,
                    RequestTime = DateTime.UtcNow,
                    RawPayload = rawPayload,
                    HttpStatus = StatusCodes.Status400BadRequest,
                    Status = RequestStatus.ValidationFailed,
                    ValidationDetails = JsonSerializer.Serialize(validationResult.Errors),
                    ProcessStatus = ProcessStatus.Error,
                    ProcessError = null
                };

                await _customerRepository.SaveCustomerLogAsync(customerLog);

                return (
                    false,
                    new ApiFailureResponseDto
                    {
                        Status = "Failure",
                        Message = "Validation failed for one or more fields.",
                        ValidationErrors = validationResult.Errors
                    },
                    StatusCodes.Status400BadRequest
                );
            }

            // Validation Success
            var successLog = new CustomerLogEntity
            {
                LogId = logId,
                RequestTime = DateTime.UtcNow,
                RawPayload = rawPayload,
                HttpStatus = StatusCodes.Status202Accepted,
                Status = RequestStatus.Success,
                ValidationDetails = null,
                ProcessStatus = ProcessStatus.Pending,
                ProcessError = null
            };

            await _customerRepository.SaveCustomerLogAsync(successLog);

            return (
                true,
                new ApiSuccessResponseDto
                {
                    Status = "Success",
                    Message = "Customer data received and queued for processing.",
                    ReferenceId = logId
                },
                StatusCodes.Status202Accepted
            );
        }
    }
}
