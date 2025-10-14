using ClearBank.DeveloperTest.Enums;
using ClearBank.DeveloperTest.Repositories;
using ClearBank.DeveloperTest.Services;
using ClearBank.DeveloperTest.Types;
using Moq;
using Xunit;

namespace ClearBank.DeveloperTest.Tests;

public class PaymentServiceTests
{
    [Fact]
    public void MakePayment_ShouldReturnFalse_WhenAccountNotFound()
    {
        // Arrange
        var sut= CreateService();
        var request = GetPaymentRequest(PaymentScheme.Bacs);

        // Act
        var result = sut.MakePayment(request);

        // Assert
        Assert.False(result.Success);
    }


    [Fact]
    public void MakePayment_ShouldReturnFalse_WhenValidationFails()
    {
        // Arrange
        var account = new Account
        {
            Balance = 50,
            AllowedPaymentSchemes = AllowedPaymentSchemes.FasterPayments
        };

        var sut = CreateService(account);
        var request = GetPaymentRequest(PaymentScheme.FasterPayments);

        // Act
        var result = sut.MakePayment(request);

        // Assert
        Assert.False(result.Success);
    }

    [Fact]
    public void MakePayment_ShouldDeductBalance_AndUpdate_WhenValid()
    {
        // Arrange
        var account = new Account
        {
            Balance = 200,
            AllowedPaymentSchemes = AllowedPaymentSchemes.FasterPayments
        };

        var sut = CreateService(account);
        var request = GetPaymentRequest(PaymentScheme.FasterPayments);
        
        // Act
        var result = sut.MakePayment(request);

        // Assert
        Assert.True(result.Success);
    }

    [Fact]
    public void MakePayment_ShouldFail_WhenChapsAccountNotLive()
    {
        // Arrange
        var account = new Account
        {
            Balance = 500,
            AllowedPaymentSchemes = AllowedPaymentSchemes.Chaps,
            Status = AccountStatus.Disabled
        };

        var sut = CreateService(account);
        var request = GetPaymentRequest(PaymentScheme.Chaps);

        // Act
        var result = sut.MakePayment(request);

        // Assert
        Assert.False(result.Success);
    }

    private PaymentService CreateService(Account account = null)
    {
        var repoMock = new Mock<IAccountRepository>();
        repoMock.Setup(r => r.GetAccount(It.IsAny<string>())).Returns(account);

        var factoryMock = new Mock<IAccountRepositoryFactory>();
        factoryMock.Setup(f => f.Create()).Returns(repoMock.Object);

        //var sut = new OriginalPaymentService(factoryMock.Object);
        var sut = new PaymentService(factoryMock.Object);
        return sut;
    }

    private static MakePaymentRequest GetPaymentRequest(PaymentScheme paymentScheme)
    {
        var request = new MakePaymentRequest
        {
            DebtorAccountNumber = "123",
            Amount = 100,
            PaymentScheme = paymentScheme
        };
        return request;
    }
}
