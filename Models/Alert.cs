
namespace AlertsApi.Models;
public class Alert
{
    public Guid Id { get; init; } = Guid.NewGuid();
    public required string Message { get; set; }

    public AlertStatus Status { get; set; } = AlertStatus.Draft;

    public required string Area { get; set; }

    public DateTimeOffset CreatedAt { get; init; } = DateTimeOffset.UtcNow;
}