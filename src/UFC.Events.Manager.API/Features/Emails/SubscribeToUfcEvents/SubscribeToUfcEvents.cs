using UFC.Events.Manager.API.Entities;
using UFC.Events.Manager.API.Features.Emails.AddSubscribers;
using UFC.Events.Manager.API.Features.Emails.GetSubscribers;
using UFC.Events.Manager.API.Features.Emails.ValidateEmail;
using UFC.Events.Manager.API.Features.UFCEvents.EventsSender;
using UFC.Events.Manager.API.Features.UFCEvents.GetEvents;

namespace UFC.Events.Manager.API.Features.Emails.SubscribeToUfcEvents;

public sealed class SubscribeToUfcEvents : ISubscribeToUfcEvents
{
    private readonly IValidateEmail _validateEmail;
    private readonly IGetSubscribers _getSubscribers;
    private readonly IAddSubscribers _addSubscribers;
    private readonly IGetUfcEvents _getUfcEvents;
    private readonly IUfcEventsSender _ufcEventsSender;
    private readonly TimeProvider _timeProvider;

    public SubscribeToUfcEvents(
        IValidateEmail validateEmail,
        IGetSubscribers getSubscribers,
        IAddSubscribers addSubscribers,
        IGetUfcEvents getUfcEvents,
        IUfcEventsSender ufcEventsSender,
        TimeProvider timeProvider)
    {
        _validateEmail = validateEmail;
        _getSubscribers = getSubscribers;
        _addSubscribers = addSubscribers;
        _getUfcEvents = getUfcEvents;
        _ufcEventsSender = ufcEventsSender;
        _timeProvider = timeProvider;
    }

    public async Task ExecuteAsync(string email)
    {
        if (!_validateEmail.Execute(email))
            return;

        if (await _getSubscribers.ExistsAsync(email))
            return;

        await _addSubscribers.ExecuteAsync(email);

        DateOnly today = DateOnly.FromDateTime(_timeProvider.GetUtcNow().UtcDateTime);
        List<UFCEvent> upcomingEvents = (await _getUfcEvents.ExecuteAsync())
            .Where(ufcEvent => ufcEvent.Date > today)
            .ToList();

        if (upcomingEvents.Count == 0)
            return;

        Subscriber subscriber = new() { Email = email };
        await _ufcEventsSender.ExecuteAsync(upcomingEvents, [subscriber]);
    }
}
