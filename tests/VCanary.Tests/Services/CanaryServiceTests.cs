using Xunit;
using VCanary.Services;

namespace VCanary.Tests.Services;

public sealed class CanaryServiceTests
{
    [Theory]
    [InlineData(" VCanary ", "vcanary")]
    [InlineData("CANARY", "canary")]
    public void NormalizeIdentityReturnsStableValue(
        string input,
        string expected)
    {
        var service = new CanaryService();

        var result = service.NormalizeIdentity(input);

        Assert.Equal(expected, result);
    }
}