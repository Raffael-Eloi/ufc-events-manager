using UFC.Events.Manager.API.Entities;
using UFC.Events.Manager.API.Enums;

namespace UFC.Events.Manager.API.Tests.Entities;

public class UfcEventTest
{
    [Test]
    public void GivenUfcEvent_WhenTypeIsFightNight_ThenTheTitleShouldContainFightNight()
    {
        // Arrange
        UFCEvent fightNight = new()
        {
            Name = "DU PLESSIS x USMAN",
            Type = UFCEventType.FightNight,
            Date = new DateOnly(2026, 07, 18),
            City = "Oklahoma",
            Arena = "Paycom Center",
            Country = "United States",
            PreliminaryCardStartTime = new DateTime(2026, 07, 18, 18, 0, 0, DateTimeKind.Utc),
            MainCardStartTime = new DateTime(2026, 07, 18, 21, 0, 0, DateTimeKind.Utc)
        };
        
        // Act
        string title = fightNight.Title();

        // Assert
        Assert.That(title, Is.EqualTo($"UFC Fight Night - {fightNight.Name}"));
    }
    
    [Test]
    public void GivenUfcEvent_WhenTypeIsNumberedEvent_ThenTheTitleShouldContainNumberedEvent()
    {
        // Arrange
        UFCEvent numberedEvent = new()
        {
            Name = "MCGREGOR x HOLLOWAY",
            Type = UFCEventType.NumberedEvent,
            Number = 329,
            Date = new DateOnly(2026, 07, 11),
            City = "Las Vegas",
            Arena = "T-Mobile Arena",
            Country = "United States",
            PreliminaryCardStartTime = new DateTime(2026, 07, 11, 18, 0, 0, DateTimeKind.Utc),
            MainCardStartTime = new DateTime(2026, 07, 11, 22, 0, 0, DateTimeKind.Utc)
        };
        
        // Act
        string title = numberedEvent.Title();

        // Assert
        Assert.That(title, Is.EqualTo($"UFC {numberedEvent.Number} - {numberedEvent.Name}"));
    }
    
    [Test]
    public void GivenUfcEvent_WhenHaveInformationFilled_ThenTheDescriptionShouldBe()
    {
        // Arrange
        UFCEvent numberedEvent = new()
        {
            Name = "MCGREGOR x HOLLOWAY",
            Type = UFCEventType.NumberedEvent,
            Number = 329,
            Date = new DateOnly(2026, 07, 11),
            City = "Las Vegas",
            Arena = "T-Mobile Arena",
            Country = "United States",
            PreliminaryCardStartTime = new DateTime(2026, 07, 11, 18, 0, 0, DateTimeKind.Utc),
            MainCardStartTime = new DateTime(2026, 07, 11, 22, 0, 0, DateTimeKind.Utc)
        };
        
        // Act
        string description = numberedEvent.Description();

        // Assert
        string expectedDescription =
            $"{numberedEvent.Arena}, {numberedEvent.City}, {numberedEvent.Country}. Prelims start at {numberedEvent.PreliminaryCardStartTime:t}, Main Card at {numberedEvent.MainCardStartTime:t}.";
        Assert.That(description, Is.EqualTo(expectedDescription));
    }
    
    [Test]
    public void GivenUfcEvent_WhenHaveFights_ThenTheDescriptionShouldListThemBySegment()
    {
        // Arrange
        UFCEvent ufcEvent = EventWithFights();
        
        // Act
        string description = ufcEvent.Description();

        // Assert
        Assert.That(description, Does.EndWith(
            "\n\nMain Card\nMcGregor x Holloway - Welterweight" +
            "\n\nPrelims\nSmith x Jones - Lightweight" +
            "\n\nEarly Prelims\nSilva x Costa - Flyweight"));
    }
    
    [Test]
    public void GivenUfcEvent_WhenHaveFights_ThenTheHtmlDescriptionShouldListThemBySegment()
    {
        // Arrange
        UFCEvent ufcEvent = EventWithFights();
        
        // Act
        string html = ufcEvent.HtmlDescription();

        // Assert
        Assert.That(html, Does.EndWith(
            "<h3>Main Card</h3><ul><li>McGregor x Holloway - Welterweight</li></ul>" +
            "<h3>Prelims</h3><ul><li>Smith x Jones - Lightweight</li></ul>" +
            "<h3>Early Prelims</h3><ul><li>Silva x Costa - Flyweight</li></ul>"));
    }
    
    [Test]
    public void GivenUfcEvent_WhenTextContainsHtmlCharacters_ThenTheHtmlDescriptionShouldEncodeThem()
    {
        // Arrange
        UFCEvent ufcEvent = EventWithFights(redFighter: "<b>McGregor</b>");
        
        // Act
        string html = ufcEvent.HtmlDescription();

        // Assert
        Assert.That(html, Does.Contain("&lt;b&gt;McGregor&lt;/b&gt;"));
    }

    [Test]
    public void GivenUfcEvent_WhenFightHasNoCardSegment_ThenItShouldBeListedLastAsFightNight()
    {
        // Arrange
        UFCEvent ufcEvent = EventWithFights();
        ufcEvent.Fights.Add(new UFCFight { RedFighter = "Lopes", BlueFighter = "Ortega", WeightClass = "Featherweight", CardSegment = null });
        
        // Act
        string html = ufcEvent.HtmlDescription();

        // Assert
        Assert.That(html, Does.EndWith("<h3>Fight Night</h3><ul><li>Lopes x Ortega - Featherweight</li></ul>"));
    }

    private static UFCEvent EventWithFights(string redFighter = "McGregor") => new()
    {
        Name = "MCGREGOR x HOLLOWAY",
        Type = UFCEventType.NumberedEvent,
        Number = 329,
        Date = new DateOnly(2026, 07, 11),
        City = "Las Vegas",
        Arena = "T-Mobile Arena",
        Country = "United States",
        PreliminaryCardStartTime = new DateTime(2026, 07, 11, 18, 0, 0, DateTimeKind.Utc),
        MainCardStartTime = new DateTime(2026, 07, 11, 22, 0, 0, DateTimeKind.Utc),
        Fights =
        [
            new UFCFight { RedFighter = "Silva", BlueFighter = "Costa", WeightClass = "Flyweight", CardSegment = UFCCardSegment.EarlyPrelims },
            new UFCFight { RedFighter = "Smith", BlueFighter = "Jones", WeightClass = "Lightweight", CardSegment = UFCCardSegment.Prelims },
            new UFCFight { RedFighter = redFighter, BlueFighter = "Holloway", WeightClass = "Welterweight", CardSegment = UFCCardSegment.MainCard }
        ]
    };
}