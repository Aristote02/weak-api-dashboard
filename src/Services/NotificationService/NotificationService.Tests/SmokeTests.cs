namespace NotificationService.Tests;

public class SmokeTests
{
    [Theory, AutoData]
    public void AutoFixture_And_FluentAssertions_Are_Available(string value)
    {
        value.Should().NotBeNullOrWhiteSpace();
    }

    [Fact]
    public void Moq_Is_Available()
    {
        var mock = new Mock<ICloneable>();
        mock.Setup(x => x.Clone()).Returns("ok");

        mock.Object.Clone().Should().Be("ok");
    }
}
