namespace AlertsApi.DTOs
{
    public record CreateAlertDto (string Message,string Area);
}

public record AlertDto(Guid Id, string Message, string Status, string Area, DateTimeOffset CreatedAt);