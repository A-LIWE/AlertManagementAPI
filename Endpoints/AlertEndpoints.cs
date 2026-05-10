using AlertsApi.DTOs;
using AlertsApi.Services;
namespace AlertsApi.Endpoints;
public static class AlertEndpoints
{
    public static void MapAlertEndpoints(this WebApplication app)
    {
        app.MapPost("/alerts", async (CreateAlertDto createAlertDto, IAlertService alertService) =>
        {
            try
            {
                var alert = await alertService.CreateAlertAsync(createAlertDto);
                return Results.Created($"/alerts/{alert.Id}", alert);
            }
            catch (Exception ex)
            {
                return Results.BadRequest(ex.Message);
            }
        });

        app.MapGet("/alerts", async (IAlertService alertService) =>
        {
            var alerts = await alertService.GetAllAlertsAsync();
            return Results.Ok(alerts);
        });

        app.MapGet("/alerts/{id:guid}", async (Guid id, IAlertService alertService) =>
        {
            var alert = await alertService.GetAlertByIdAsync(id);
            if (alert == null) return Results.NotFound();
            return Results.Ok(alert);
        });

        app.MapPost("/alerts/{id:guid}/publish", async (Guid id, IAlertService alertService) =>
        {
            try
            {
                var alert = await alertService.PublishAsync(id);
                return Results.Ok(alert);
            }
            catch (Exception ex)
            {
                return Results.BadRequest(ex.Message);
            }
        });

        app.MapPost("/alerts/{id:guid}/cancel", async (Guid id, IAlertService alertService) =>
        {
            try
            {
                var alert = await alertService.CancelAsync(id);
                return Results.Ok(alert);
            }
            catch (Exception ex)
            {
                return Results.BadRequest(ex.Message);
            }
        });

        app.MapDelete("/alerts/{id:guid}", async (Guid id, IAlertService alertService) =>
        {
            try
            {
                await alertService.DeleteAlertAsync(id);
                return Results.NoContent();
            }
            catch (Exception ex)
            {
                return Results.BadRequest(ex.Message);
            }
        });
    }
}