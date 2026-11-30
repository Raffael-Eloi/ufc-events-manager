using Moq;
using UFC.Events.Manager.API.Entities;
using UFC.Events.Manager.API.Enums;
using UFC.Events.Manager.API.Features.Emails.AddSubscribers;
using UFC.Events.Manager.API.Features.Emails.GetSubscribers;
using UFC.Events.Manager.API.Features.Emails.SubscribeToUfcEvents;
using UFC.Events.Manager.API.Features.Emails.ValidateEmail;
using UFC.Events.Manager.API.Features.UFCEvents.EventsSender;
using UFC.Events.Manager.API.Features.UFCEvents.GetEvents;

namespace UFC.Events.Manager.API.Tests.Features.Emails;

internal class SubscribeToUfcEventsTest
{
    private Mock<IValidateEmail> _validateEmailMock;
    private Mock<IGetSubscribers> _getSubscribersMock;
    private Mock<IAddSubscribers> _addSubscribersMock;
    private Mock<IGetUfcEvents> _getUfcEventsMock;
    private Mock<IUfcEventsSender> _ufcEventsSenderMock;
    private Mock<TimeProvider> _timeProviderMock;
    private ISubscribeToUfcEvents _subscribeToUfcEvents;

    [SetUp]
    public void Setup()
    {
        _validateEmailMock = new Mock<IValidateEmail>();
        _getSubscribersMock = new Mock<IGetSubscribers>();
        _addSubscribersMock = new Mock<IAddSubscribers>();
        _getUfcEventsMock = new Mock<IGetUfcEvents>();
        _ufcEventsSenderMock = new Mock<IUfcEventsSender>();
        _timeProviderMock = new Mock<TimeProvider>();

        _subscribeToUfcEvents = new SubscribeToUfcEvents(
            _validateEmailMock.Object,
            _getSubscribersMock.Object,
            _addSubscribersMock.Object,
            _getUfcEventsMock.Object,
            _ufcEventsSenderMock.Object,
            _timeProviderMock.Object);
    }

    [Test]
    public async Task GivenInvalidEmail_WhenSubscribing_ThenNothingShouldBeAddedOrSent()
    {
        // Arrange
        const string email = "invalid-email";
        _validateEmailMock.Setup(validator => validator.Execute(email)).Returns(false);

        // Act
        await _subscribeToUfcEvents.ExecuteAsync(email);

        // Assert
        _addSubscribersMock.Verify(add => add.ExecuteAsync(It.IsAny<string>()), Times.Never);
        _ufcEventsSenderMock.Verify(
            sender => sender.ExecuteAsync(It.IsAny<IEnumerable<UFCEvent>>(), It.IsAny<IEnumerable<Subscriber>>()),
            Times.Never);
    }

    [Test]
    public async Task GivenExistingSubscriber_WhenSubscribing_ThenNothingShouldBeAddedOrSent()
    {
        // Arrange
        const string email = "john@gmail.com";
        _validateEmailMock.Setup(validator => validator.Execute(email)).Returns(true);
        _getSubscribersMock.Setup(get => get.ExistsAsync(email)).ReturnsAsync(true);

        // Act
        await _subscribeToUfcEvents.ExecuteAsync(email);

        // Assert
        _addSubscribersMock.Verify(add => add.ExecuteAsync(It.IsAny<string>()), Times.Never);
        _ufcEventsSenderMock.Verify(
            sender => sender.ExecuteAsync(It.IsAny<IEnumerable<UFCEvent>>(), It.IsAny<IEnumerable<Subscriber>>()),
            Times.Never);
    }

    [Test]
    public async Task GivenNewSubscriber_WhenSubscribing_ThenTheSubscriberShouldBeAdded()
    {
        // Arrange
        const string email = "john@gmail.com";
        ArrangeNewSubscriber(email, []);

        // Act
        await _subscribeToUfcEvents.ExecuteAsync(email);

        // Assert
        _addSubscribersMock.Verify(add => add.ExecuteAsync(email), Times.Once);
    }

    [Test]
    public async Task GivenNewSubscriberAndUpcomingEvents_WhenSubscribing_ThenOnlyTheUpcomingEventsShouldBeSentToTheSubscriber()
    {
        // Arrange
        const string email = "john@gmail.com";
        UFCEvent pastEvent = CreateEvent(1, new DateOnly(2026, 11, 29));
        UFCEvent todayEvent = CreateEvent(2, new DateOnly(2026, 11, 30));
        UFCEvent upcomingEvent1 = CreateEvent(3, new DateOnly(2026, 12, 1));
        UFCEvent upcomingEvent2 = CreateEvent(4, new DateOnly(2026, 12, 15));
        ArrangeNewSubscriber(email, [pastEvent, todayEvent, upcomingEvent1, upcomingEvent2]);

        // Act
        await _subscribeToUfcEvents.ExecuteAsync(email);

        // Assert
        _ufcEventsSenderMock.Verify(
            sender => sender.ExecuteAsync(
                It.Is<IEnumerable<UFCEvent>>(events => events.SequenceEqual(new[] { upcomingEvent1, upcomingEvent2 })),
                It.Is<IEnumerable<Subscriber>>(subscribers => subscribers.Single().Email == email)),
            Times.Once);
    }

    [Test]
    public async Task GivenNewSubscriberAndOnlyPastEvents_WhenSubscribing_ThenNoEventsShouldBeSent()
    {
        // Arrange
        const string email = "john@gmail.com";
        ArrangeNewSubscriber(email, [CreateEvent(1, new DateOnly(2026, 11, 29)), CreateEvent(2, new DateOnly(2026, 11, 30))]);

        // Act
        await _subscribeToUfcEvents.ExecuteAsync(email);

        // Assert
        _ufcEventsSenderMock.Verify(
            sender => sender.ExecuteAsync(It.IsAny<IEnumerable<UFCEvent>>(), It.IsAny<IEnumerable<Subscriber>>()),
            Times.Never);
    }

    [Test]
    public async Task GivenNewSubscriberAndNoEvents_WhenSubscribing_ThenNoEventsShouldBeSent()
    {
        // Arrange
        const string email = "john@gmail.com";
        ArrangeNewSubscriber(email, []);

        // Act
        await _subscribeToUfcEvents.ExecuteAsync(email);

        // Assert
        _ufcEventsSenderMock.Verify(
            sender => sender.ExecuteAsync(It.IsAny<IEnumerable<UFCEvent>>(), It.IsAny<IEnumerable<Subscriber>>()),
            Times.Never);
    }

    private void ArrangeNewSubscriber(string email, IEnumerable<UFCEvent> events)
    {
        _validateEmailMock.Setup(validator => validator.Execute(email)).Returns(true);
        _getSubscribersMock.Setup(get => get.ExistsAsync(email)).ReturnsAsync(false);
        _getUfcEventsMock.Setup(get => get.ExecuteAsync()).ReturnsAsync(events);
        _timeProviderMock.Setup(time => time.GetUtcNow())
            .Returns(new DateTimeOffset(2026, 11, 30, 12, 0, 0, TimeSpan.Zero));
    }

    private static UFCEvent CreateEvent(int id, DateOnly date) => new()
    {
        Id = id,
        Name = $"Event {id}",
        Type = UFCEventType.FightNight,
        Date = date,
        City = "Las Vegas",
        Arena = "T-Mobile Arena",
        Country = "United States",
        PreliminaryCardStartTime = date.ToDateTime(new TimeOnly(18, 0), DateTimeKind.Utc),
        MainCardStartTime = date.ToDateTime(new TimeOnly(22, 0), DateTimeKind.Utc)
    };
}
