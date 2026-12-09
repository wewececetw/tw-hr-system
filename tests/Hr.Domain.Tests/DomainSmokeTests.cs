namespace Hr.Domain.Tests;

public class DomainSmokeTests
{
    [Fact]
    public void Domain_Assembly_Loads()
    {
        var name = typeof(AssemblyMarker).Assembly.GetName().Name;

        Assert.Equal("Hr.Domain", name);
    }
}
