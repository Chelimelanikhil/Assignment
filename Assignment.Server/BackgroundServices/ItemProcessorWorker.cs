using Assignment.Server.Services.Interfaces;

namespace Assignment.Server.BackgroundServices
{
    public class ItemProcessorWorker : BackgroundService
    {
        private readonly IServiceProvider _serviceProvider;

        public ItemProcessorWorker(IServiceProvider serviceProvider)
        {
            _serviceProvider = serviceProvider;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            Console.WriteLine("******** Item Processor Worker Started ********");

            while (!stoppingToken.IsCancellationRequested)
            {
                try
                {
                    Console.WriteLine("Checking pending items...");

                    using var scope = _serviceProvider.CreateScope();

                    var processor = scope.ServiceProvider
                        .GetRequiredService<IItemProcessorService>();

                    await processor.ProcessPendingItemsAsync();
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Item Worker Error: {ex}");
                }

                await Task.Delay(TimeSpan.FromSeconds(30), stoppingToken);
            }
        }
    }
}
