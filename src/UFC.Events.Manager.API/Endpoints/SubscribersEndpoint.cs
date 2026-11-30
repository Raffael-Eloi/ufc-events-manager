using Microsoft.AspNetCore.Mvc;
using UFC.Events.Manager.API.Features.Emails.SubscribeToUfcEvents;

namespace UFC.Events.Manager.API.Endpoints;

public sealed class SubscribersEndpoint
{
    public static void Map(WebApplication app)
    {
        app.MapPost("/api/v1.0/subscribers", async (
            [FromServices] ISubscribeToUfcEvents subscribeToUfcEvents,
            [FromBody] AddSubscriberRequest request) =>
        {
            await subscribeToUfcEvents.ExecuteAsync(request.Email);

            return Results.Ok();
        });
    }
}

public sealed record AddSubscriberRequest(string Email);
