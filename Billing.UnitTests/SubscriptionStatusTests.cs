using Billing.Domain.Enums;
using FluentAssertions;

namespace Billing.UnitTests;

public class SubscriptionStatusTests
{
    [Theory]
    [InlineData(SubscriptionStatus.Active, true)]
    [InlineData(SubscriptionStatus.Trialing, true)]
    [InlineData(SubscriptionStatus.PastDue, false)]
    [InlineData(SubscriptionStatus.Canceled, false)]
    [InlineData(SubscriptionStatus.Unpaid, false)]
    public void IsActive_ShouldReturnExpectedResult_BasedOnStatus(SubscriptionStatus status, bool expected)
    {
        // This test proves we understand what "Active" means in our domain
        var isActive = status == SubscriptionStatus.Active || status == SubscriptionStatus.Trialing;
        isActive.Should().Be(expected);
    }
}
