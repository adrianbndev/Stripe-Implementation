using Billing.Application.Billing.Queries.GetSubscriptionStatus;
using Billing.Domain.Entities;
using Billing.Domain.Enums;
using Billing.Domain.Repositories;
using FluentAssertions;
using Moq;

namespace Billing.UnitTests;

public class GetSubscriptionStatusQueryHandlerTests
{
    private readonly Mock<ISubscriptionRepository> _subscriptionRepositoryMock;
    private readonly GetSubscriptionStatusQueryHandler _handler;

    public GetSubscriptionStatusQueryHandlerTests()
    {
        _subscriptionRepositoryMock = new Mock<ISubscriptionRepository>();
        _handler = new GetSubscriptionStatusQueryHandler(_subscriptionRepositoryMock.Object);
    }

    [Fact]
    public async Task Handle_ShouldReturnSuccess_WhenSubscriptionExists()
    {
        // Arrange
        var tenantId = Guid.NewGuid();
        var subscription = new Subscription
        {
            TenantId = tenantId,
            Status = SubscriptionStatus.Active,
            PlanType = PlanType.Premium,
            PeriodEnd = DateTime.UtcNow.AddDays(30)
        };

        _subscriptionRepositoryMock.Setup(x => x.GetByTenantIdAsync(tenantId))
            .ReturnsAsync(subscription);

        var query = new GetSubscriptionStatusQuery(tenantId);

        // Act
        var result = await _handler.Handle(query, CancellationToken.None);

        // Assert
        result.IsSuccess.Should().BeTrue();
        result.Value.Status.Should().Be(SubscriptionStatus.Active);
        result.Value.PlanType.Should().Be(PlanType.Premium);
    }

    [Fact]
    public async Task Handle_ShouldReturnFailure_WhenSubscriptionDoesNotExist()
    {
        // Arrange
        var tenantId = Guid.NewGuid();
        _subscriptionRepositoryMock.Setup(x => x.GetByTenantIdAsync(tenantId))
            .ReturnsAsync((Subscription)null);

        var query = new GetSubscriptionStatusQuery(tenantId);

        // Act
        var result = await _handler.Handle(query, CancellationToken.None);

        // Assert
        result.IsFailure.Should().BeTrue();
        result.Error.Code.Should().Be("Subscription.NotFound");
    }
}
