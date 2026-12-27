using FeedbackHub.Domain.Services.Interface;

namespace FeedbackHub.Server.Services
{
    /// <summary>Looks every hour, and when the application starts, for tickets to remind people of.</summary>
    public class DueReminderWorker : BackgroundService
    {
        private static readonly TimeSpan Interval = TimeSpan.FromHours(1);

        private readonly IServiceScopeFactory _scopeFactory;
        private readonly ILogger<DueReminderWorker> _logger;

        public DueReminderWorker(IServiceScopeFactory scopeFactory, ILogger<DueReminderWorker> logger)
        {
            _scopeFactory = scopeFactory;
            _logger = logger;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            using var timer = new PeriodicTimer(Interval);
            do
            {
                try
                {
                    using var scope = _scopeFactory.CreateScope();
                    await scope.ServiceProvider.GetRequiredService<IDueReminderService>().SendAsync(DateOnly.FromDateTime(DateTime.Today), stoppingToken);
                }
                catch (Exception ex) when (!stoppingToken.IsCancellationRequested)
                {
                    _logger.LogError(ex, "Failed to send reminders of tickets that are due");
                }
            }
            while (await timer.WaitForNextTickAsync(stoppingToken));
        }
    }
}
