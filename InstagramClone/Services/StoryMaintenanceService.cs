using InstagramClone.Data;
using Microsoft.EntityFrameworkCore;

namespace InstagramClone.Services;

public class StoryMaintenanceService : BackgroundService
{
    private readonly IServiceProvider _services;
    private readonly ILogger<StoryMaintenanceService> _logger;

    public StoryMaintenanceService(IServiceProvider services, ILogger<StoryMaintenanceService> logger)
    {
        _services = services;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken ct)
    {
        while (!ct.IsCancellationRequested)
        {
            try
            {
                await using var scope = _services.CreateAsyncScope();
                var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

                _logger.LogInformation("Story Maintenance: [START] Running cleanup job at {Time}", DateTime.UtcNow);

                // 1. Soft-delete expired stories (ExpiresAt <= now)
                var now = DateTime.UtcNow;
                var softDeleted = await db.Stories
                    .Where(s => !s.IsDeleted && s.ExpiresAt <= now)
                    .ExecuteUpdateAsync(s => s
                        .SetProperty(x => x.IsDeleted, true)
                        .SetProperty(x => x.UpdatedAt, now), ct);

                if (softDeleted > 0)
                    _logger.LogInformation("Story Maintenance: Soft-deleted {Count} expired stories.", softDeleted);

                // 2. Hard-delete old soft-deleted stories (older than 7 days)
                var cutoff = now.AddDays(-7);
                var hardDeleted = await db.Stories
                    .Where(s => s.IsDeleted && s.UpdatedAt < cutoff)
                    .ExecuteDeleteAsync(ct);

                if (hardDeleted > 0)
                    _logger.LogInformation("Story Maintenance: Hard-deleted {Count} old soft-deleted stories.", hardDeleted);
                
                _logger.LogInformation("Story Maintenance: [FINISH] Job completed successfully at {Time}", DateTime.UtcNow);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in StoryMaintenanceService.");
            }

            try
            {
                // Wait 1 hour
                await Task.Delay(TimeSpan.FromHours(1), ct);
            }
            catch (TaskCanceledException)
            {
                // Ignore gracefully, application shutting down
            }
        }
    }
}
