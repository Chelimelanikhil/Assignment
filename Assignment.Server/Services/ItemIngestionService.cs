using System.Text.Json;
using Assignment.Server.DTOs.Common;
using Assignment.Server.DTOs.Item;
using Assignment.Server.Entities;
using Assignment.Server.Repositories.Interfaces;
using Assignment.Server.Services.Interfaces;
using Assignment.Server.Validators;
using Microsoft.AspNetCore.Http;

namespace Assignment.Server.Services
{
    public class ItemIngestionService : IItemIngestionService
    {
        private readonly IItemRepository _itemRepository;
        private readonly IItemValidator _itemValidator;

        public ItemIngestionService(
            IItemRepository itemRepository,
            IItemValidator itemValidator)
        {
            _itemRepository = itemRepository;
            _itemValidator = itemValidator;
        }

        public async Task<(bool Success, object Response, int StatusCode)>
            IngestAsync(ItemRequestDto request)
        {
            var validation = _itemValidator.Validate(request);

            var logId = Guid.NewGuid();

            var rawPayload = JsonSerializer.Serialize(request);

            if (!validation.IsValid)
            {
                var log = new ItemLogEntity
                {
                    LogId = logId,
                    RequestTime = DateTime.UtcNow,
                    RawPayload = rawPayload,
                    HttpStatus = 400,
                    Status = RequestStatus.ValidationFailed,
                    ValidationDetails =
                        JsonSerializer.Serialize(validation.Errors),
                    ProcessStatus = ProcessStatus.Error
                };

                await _itemRepository.SaveItemLogAsync(log);

                return
                (
                    false,
                    new ApiFailureResponseDto
                    {
                        Status = "Failure",
                        Message =
                            "Validation failed for one or more fields.",
                        ValidationErrors = validation.Errors
                    },
                    400
                );
            }

            var successLog = new ItemLogEntity
            {
                LogId = logId,
                RequestTime = DateTime.UtcNow,
                RawPayload = rawPayload,
                HttpStatus = 202,
                Status = RequestStatus.Success,
                ProcessStatus = ProcessStatus.Pending
            };

            await _itemRepository.SaveItemLogAsync(successLog);

            return
            (
                true,
                new ApiSuccessResponseDto
                {
                    Status = "Success",
                    Message =
                        "Item data received and queued for processing.",
                    ReferenceId = logId
                },
                202
            );
        }
    }
}