using System.Text.Json;
using Assignment.Server.DTOs.Common;
using Assignment.Server.DTOs.Customer;
using Assignment.Server.Entities;
using Assignment.Server.Repositories.Interfaces;
using Assignment.Server.Services.Interfaces;

namespace Assignment.Server.Services
{
    public class CustomerProcessorService : ICustomerProcessorService
    {
        private readonly ICustomerRepository _customerRepository;
        private readonly IMasterRepository _masterRepository;

        public CustomerProcessorService(
            ICustomerRepository customerRepository,
            IMasterRepository masterRepository)
        {
            _customerRepository = customerRepository;
            _masterRepository = masterRepository;
        }

        public async Task ProcessPendingCustomersAsync()
        {
            Console.WriteLine("Processor Started");

            var logs = await _customerRepository.GetPendingCustomerLogsAsync();

            Console.WriteLine($"Pending Records: {logs.Count()}");

            foreach (var log in logs)
            {
                Console.WriteLine($"Processing Log: {log.LogId}");

                try
                {
                    var customer = JsonSerializer.Deserialize<CustomerRequestDto>(log.RawPayload);

                    Console.WriteLine("JSON Deserialized");

                    var regionId = await _masterRepository.UpsertRegionAsync(
                        customer!.RegionCode,
                        customer.RegionName);

                    Console.WriteLine($"Region Id = {regionId}");

                    var cityId = await _masterRepository.UpsertCityAsync(
                        customer.CityCode,
                        customer.CityName,
                        regionId);

                    Console.WriteLine($"City Id = {cityId}");

                    var paymentTermId = await _masterRepository.UpsertPaymentTermAsync(
                        customer.PaymentTermCode!,
                        customer.PaymentTermName!,
                        customer.CreditDays);

                    Console.WriteLine($"PaymentTerm Id = {paymentTermId}");

                    var channelId = await _masterRepository.UpsertChannelAsync(
                        customer.ChannelCode!,
                        customer.ChannelName!);

                    Console.WriteLine($"Channel Id = {channelId}");

                    await _customerRepository.UpsertCustomerAsync(new CustomerEntity
                    {
                        CustomerCode = customer.CustomerCode,
                        CustomerName = customer.CustomerName,
                        ContactNo = customer.ContactNo,
                        Email = customer.Email,
                        CityId = cityId,
                        PaymentTermId = paymentTermId,
                        ChannelId = channelId,
                        CustomerType = customer.CustomerType,
                        CreditLimit = customer.CreditLimit,
                        IsActive = customer.IsActive,
                        IsBlocked = customer.IsBlocked
                    });

                    Console.WriteLine("Customer Saved");

                    await _customerRepository.UpdateProcessStatusAsync(
                        log.LogId,
                        ProcessStatus.Processed,
                        null);

                    Console.WriteLine("Status Updated");
                }
                catch (Exception ex)
                {
                    Console.WriteLine("ERROR:");
                    Console.WriteLine(ex.ToString());

                    await _customerRepository.UpdateProcessStatusAsync(
                        log.LogId,
                        ProcessStatus.Error,
                        ex.ToString());
                }
            }
        }
    }
}