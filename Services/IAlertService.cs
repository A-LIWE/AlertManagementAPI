using AlertsApi.DTOs;
namespace AlertsApi.Services;
public interface IAlertService
{
    Task<AlertDto> CreateAlertAsync(CreateAlertDto createAlertDto);
    Task<IEnumerable<AlertDto>> GetAllAlertsAsync();
    Task<AlertDto?> GetAlertByIdAsync(Guid id);
    Task<AlertDto> PublishAsync(Guid id);
    Task<AlertDto> CancelAsync(Guid id);
    Task DeleteAlertAsync(Guid id);
}
