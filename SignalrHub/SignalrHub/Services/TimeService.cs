using Microsoft.AspNetCore.SignalR;
using SignalrHub.Hubs;

namespace SignalrHub.Services
{
    public class TimeService : BackgroundService
    {
        private readonly IHubContext<TimeHub> _hubContext;

        public TimeService(IHubContext<TimeHub> hubContext)
        {
            _hubContext = hubContext;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            Console.WriteLine("TimeService started.");
            while (!stoppingToken.IsCancellationRequested)
            {
                try
                {
                    var currentTime = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
                    Console.WriteLine($"TimeService sending time: {currentTime}");
                    await _hubContext.Clients.All.SendAsync("ReceiveTime", currentTime);
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error in TimeService: {ex.GetType().Name}: {ex.Message}");
                }
                await Task.Delay(1000, stoppingToken);
            }
            Console.WriteLine("TimeService stopped.");
        }
    }
}