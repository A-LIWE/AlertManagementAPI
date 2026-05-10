using AlertsApi.Models;
using AlertsApi.DTOs;
namespace AlertsApi.Services;
public class AlertService : IAlertService
{
    private readonly List<Alert> _alerts = new();
    public Task<AlertDto> CreateAlertAsync(CreateAlertDto createAlertDto)
    {
        var alert = new Alert
        {
            Message = createAlertDto.Message,
            Area = createAlertDto.Area,
        };
        _alerts.Add(alert);
        return Task.FromResult(new AlertDto(alert.Id, alert.Message, alert.Status.ToString(), alert.Area, alert.CreatedAt));
    }

    public Task<IEnumerable<AlertDto>> GetAllAlertsAsync()
    {
        var alertDtos = _alerts.Select(alert => new AlertDto(alert.Id, alert.Message, alert.Status.ToString(), alert.Area, alert.CreatedAt));
        return Task.FromResult(alertDtos);
    }

    public Task<AlertDto?> GetAlertByIdAsync(Guid id)
    {
        var alert = _alerts.FirstOrDefault(a => a.Id == id);
        if (alert == null) return Task.FromResult<AlertDto?>(null);
        return Task.FromResult<AlertDto?>(new AlertDto(alert.Id, alert.Message, alert.Status.ToString(), alert.Area, alert.CreatedAt));
    }

    public Task<AlertDto> PublishAsync(Guid id)
    {
        var alert = _alerts.FirstOrDefault(a => a.Id == id);
        if (alert == null) throw new Exception("Alert not found");
        if (alert.Status == AlertStatus.Published) throw new Exception("Alert is already published");
        if (alert.Status == AlertStatus.Cancelled) throw new Exception("You cant publish a cancelled alert");
        if (_alerts.Any(a => a.Area == alert.Area && a.Status == AlertStatus.Published)) throw new Exception("Area is already published");
        alert.Status = AlertStatus.Published;
        return Task.FromResult(new AlertDto(alert.Id, alert.Message, alert.Status.ToString(), alert.Area, alert.CreatedAt));
    }

    public Task<AlertDto> CancelAsync(Guid id)
    {
        var alert = _alerts.FirstOrDefault(a => a.Id == id);
        if (alert == null) throw new Exception("Alert not found");
        if (alert.Status == AlertStatus.Cancelled) throw new Exception("Alert is already cancelled");
        if (alert.Status == AlertStatus.Draft) throw new Exception("You cant cancel a draft alert");
        alert.Status = AlertStatus.Cancelled;
        return Task.FromResult(new AlertDto(alert.Id, alert.Message, alert.Status.ToString(), alert.Area, alert.CreatedAt));
    }

    public Task DeleteAlertAsync(Guid id)
    {
        var alert = _alerts.FirstOrDefault(a => a.Id == id);
        if (alert == null) throw new Exception("Alert not found");
        _alerts.Remove(alert);
        return Task.CompletedTask;
    }

}