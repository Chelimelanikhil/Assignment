using Assignment.Server.Services.Interfaces;

namespace Assignment.Server.BackgroundServices
{
    public class CustomerProcessorWorker : BackgroundService
    {
        private readonly IServiceProvider _serviceProvider;

        public CustomerProcessorWorker(IServiceProvider serviceProvider)
        {
            _serviceProvider = serviceProvider;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            Console.WriteLine("******** Customer Worker Started ********");

            while (!stoppingToken.IsCancellationRequested)
            {
                Console.WriteLine("Checking pending customers...");

                using var scope = _serviceProvider.CreateScope();

                var processor = scope.ServiceProvider
                    .GetRequiredService<ICustomerProcessorService>();

                await processor.ProcessPendingCustomersAsync();

                await Task.Delay(TimeSpan.FromSeconds(30), stoppingToken);
            }
        }
    }
}
