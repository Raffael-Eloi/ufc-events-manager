namespace UFC.Events.Manager.API.Features.Emails.SubscribeToUfcEvents;

public interface ISubscribeToUfcEvents
{
    Task ExecuteAsync(string email);
}
