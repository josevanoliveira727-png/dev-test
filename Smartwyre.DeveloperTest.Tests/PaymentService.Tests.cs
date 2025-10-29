using System;
using Moq;
using Smartwyre.DeveloperTest.Data;
using Smartwyre.DeveloperTest.Services;
using Smartwyre.DeveloperTest.Types;
using Xunit;

namespace Smartwyre.DeveloperTest.Tests;

public class PaymentServiceTests
{
    [Fact]
    public void Calculate_WhenRebateNotFound_ReturnsFailureWithReason()
    {
        // Arrange
        var rebateDataStoreMock = new Mock<IRebateDataStore>();
        rebateDataStoreMock.Setup(r => r.GetRebate(It.IsAny<string>())).Returns((Rebate)null);

        var productDataStoreMock = new Mock<IProductDataStore>();
        var factoryMock = new Mock<IIncentiveCalculatorFactory>();

        var service = new RebateService(rebateDataStoreMock.Object, productDataStoreMock.Object, factoryMock.Object);

        var request = new CalculateRebateRequest { RebateIdentifier = "R1", ProductIdentifier = "P1", Volume = 10 };

        // Act
        var result = service.Calculate(request);

        // Assert
        Assert.False(result.Success);
        Assert.Null(result.RebateAmount);
        Assert.Contains("not found", result.ErrorReason, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public void Calculate_WhenProductNotFound_ReturnsFailureWithReason()
    {
        // Arrange
        var rebateDataStoreMock = new Mock<IRebateDataStore>();
        rebateDataStoreMock.Setup(r => r.GetRebate(It.IsAny<string>())).Returns(new Rebate { Incentive = IncentiveType.FixedCashAmount });

        var productDataStoreMock = new Mock<IProductDataStore>();
        productDataStoreMock.Setup(p => p.GetProduct(It.IsAny<string>())).Returns((Product)null);

        var factoryMock = new Mock<IIncentiveCalculatorFactory>();

        var service = new RebateService(rebateDataStoreMock.Object, productDataStoreMock.Object, factoryMock.Object);

        var request = new CalculateRebateRequest { RebateIdentifier = "R1", ProductIdentifier = "P1", Volume = 10 };

        // Act
        var result = service.Calculate(request);

        // Assert
        Assert.False(result.Success);
        Assert.Null(result.RebateAmount);
        Assert.Contains("not found", result.ErrorReason, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public void Calculate_FixedCashAmount_Valid_ReturnsSuccessWithAmountAndMessage()
    {
        // Arrange
        var rebate = new Rebate { Identifier = "R1", Incentive = IncentiveType.FixedCashAmount, Amount = 100m };
        var product = new Product { Identifier = "P1", SupportedIncentives = SupportedIncentiveType.FixedCashAmount, Price = 50m };

        var rebateDataStoreMock = new Mock<IRebateDataStore>();
        rebateDataStoreMock.Setup(r => r.GetRebate(It.IsAny<string>())).Returns(rebate);

        var productDataStoreMock = new Mock<IProductDataStore>();
        productDataStoreMock.Setup(p => p.GetProduct(It.IsAny<string>())).Returns(product);

        var calculatorMock = new Mock<IIncentiveCalculator>();
        calculatorMock.Setup(c => c.IsApplicable(rebate, product, It.IsAny<CalculateRebateRequest>())).Returns(true);
        calculatorMock.Setup(c => c.Calculate(rebate, product, It.IsAny<CalculateRebateRequest>())).Returns(100m);

        var factoryMock = new Mock<IIncentiveCalculatorFactory>();
        factoryMock.Setup(f => f.GetCalculator(IncentiveType.FixedCashAmount)).Returns(calculatorMock.Object);

        var service = new RebateService(rebateDataStoreMock.Object, productDataStoreMock.Object, factoryMock.Object);

        var request = new CalculateRebateRequest { RebateIdentifier = "R1", ProductIdentifier = "P1", Volume = 10 };

        // Act
        var result = service.Calculate(request);

        // Assert
        Assert.True(result.Success);
        Assert.Equal(100m, result.RebateAmount);
        Assert.NotNull(result.Message);
        Assert.Contains("Successfully calculated", result.Message);
        Assert.Contains("100.00", result.Message);
        rebateDataStoreMock.Verify(r => r.StoreCalculationResult(rebate, 100m), Times.Once);
    }

    [Fact]
    public void Calculate_FixedRateRebate_InvalidInput_ReturnsFailureWithReason()
    {
        // Arrange
        var rebate = new Rebate { Incentive = IncentiveType.FixedRateRebate, Percentage = 0.1m };
        var product = new Product { SupportedIncentives = SupportedIncentiveType.FixedRateRebate, Price = 0m }; // Invalid price

        var rebateDataStoreMock = new Mock<IRebateDataStore>();
        rebateDataStoreMock.Setup(r => r.GetRebate(It.IsAny<string>())).Returns(rebate);

        var productDataStoreMock = new Mock<IProductDataStore>();
        productDataStoreMock.Setup(p => p.GetProduct(It.IsAny<string>())).Returns(product);

        var calculatorMock = new Mock<IIncentiveCalculator>();
        calculatorMock.Setup(c => c.IsApplicable(rebate, product, It.IsAny<CalculateRebateRequest>())).Returns(false);

        var factoryMock = new Mock<IIncentiveCalculatorFactory>();
        factoryMock.Setup(f => f.GetCalculator(IncentiveType.FixedRateRebate)).Returns(calculatorMock.Object);

        var service = new RebateService(rebateDataStoreMock.Object, productDataStoreMock.Object, factoryMock.Object);

        var request = new CalculateRebateRequest { RebateIdentifier = "R1", ProductIdentifier = "P1", Volume = 10 };

        // Act
        var result = service.Calculate(request);

        // Assert
        Assert.False(result.Success);
        Assert.Null(result.RebateAmount);
        Assert.Contains("does not meet criteria", result.ErrorReason, StringComparison.OrdinalIgnoreCase);
    }
}
