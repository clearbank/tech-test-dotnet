using ClearBank.DeveloperTest.Data;
using ClearBank.DeveloperTest.Services;
using ClearBank.DeveloperTest.Types;
using Microsoft.Extensions.Logging;
using Moq;
using System.Collections.Generic;
using Xunit;

namespace ClearBank.DeveloperTest.Tests
{
    public class PaymentServiceTests
    {
        private readonly Mock<IAccountDataStore> _accountDataStoreMock;

        private readonly Mock<ILogger> _loggerMock = new Mock<ILogger>();

        public PaymentServiceTests()
        {
            _accountDataStoreMock = new Mock<IAccountDataStore>();
            _loggerMock = new Mock<ILogger>();
        }

        //Define special condition accounts to be used in tests
        private readonly Account _accountNoBacs = new Account
        {
            AccountNumber = "123456",
            Balance = 500,
            Status = AccountStatus.Live,
            AllowedPaymentSchemes = AllowedPaymentSchemes.FasterPayments | AllowedPaymentSchemes.Chaps
        };

        private readonly Account _noBalanceFasterPaymentAccount = new Account
        {
            AccountNumber = "111222",
            Balance = 0,
            Status = AccountStatus.Live,
            AllowedPaymentSchemes = AllowedPaymentSchemes.FasterPayments
        };

        private readonly Account _disabledChapsAccount = new Account
        {
            AccountNumber = "111222",
            Balance = 500,
            Status = AccountStatus.Disabled,
            AllowedPaymentSchemes = AllowedPaymentSchemes.Chaps
        };

        [Fact]
        public void MakePayment_ShouldReturnFalse_WhenAccountIsNull()
        {
            // Arrange
            var paymentService = new PaymentService(_accountDataStoreMock.Object, _loggerMock.Object);
            var request = new MakePaymentRequest
            {
                DebtorAccountNumber = "12345678",
                Amount = 100,
                PaymentScheme = PaymentScheme.Bacs
            };
            _accountDataStoreMock.Setup(x => x.GetAccount(request.DebtorAccountNumber)).Returns((Account)null);
            // Act
            var result = paymentService.MakePayment(request);
            // Assert
            Assert.False(result.Success);
        }

        [Fact]
        public void MakeBacsPayment_ShouldReturnFalse_WhenAccountBacsPaymentSchemeIsDisallowed()
        {
            // Arrange
            var paymentService = new PaymentService(_accountDataStoreMock.Object, _loggerMock.Object);
            var request = new MakePaymentRequest
            {
                DebtorAccountNumber = "12345678",
                Amount = 100,
                PaymentScheme = PaymentScheme.Bacs
            };
            _accountDataStoreMock.Setup(x => x.GetAccount(request.DebtorAccountNumber)).Returns(_accountNoBacs);
            // Act
            var result = paymentService.MakePayment(request);
            // Assert
            Assert.False(result.Success);
        }

        [Fact]
        public void MakeFasterPaymentsPayment_ShouldReturnFalse_WhenAccountHasZeroBalance()
        {
            // Arrange
            var paymentService = new PaymentService(_accountDataStoreMock.Object, _loggerMock.Object);
            var request = new MakePaymentRequest
            {
                DebtorAccountNumber = "12345678",
                Amount = 100,
                PaymentScheme = PaymentScheme.FasterPayments
            };
            _accountDataStoreMock.Setup(x => x.GetAccount(request.DebtorAccountNumber)).Returns(_noBalanceFasterPaymentAccount);
            // Act
            var result = paymentService.MakePayment(request);
            // Assert
            Assert.False(result.Success);
        }

        [Fact]
        public void MakeChapsPayment_ShouldReturnFalse_WhenAccountAccountStatusIsDisabled()
        {
            // Arrange
            var paymentService = new PaymentService(_accountDataStoreMock.Object, _loggerMock.Object);
            var request = new MakePaymentRequest
            {
                DebtorAccountNumber = "12345678",
                Amount = 100,
                PaymentScheme = PaymentScheme.Chaps
            };
            _accountDataStoreMock.Setup(x => x.GetAccount(request.DebtorAccountNumber)).Returns(_disabledChapsAccount);
            // Act
            var result = paymentService.MakePayment(request);
            // Assert
            Assert.False(result.Success);
        }

        [Theory]
        [InlineData(PaymentScheme.Bacs, AllowedPaymentSchemes.Bacs)]
        [InlineData(PaymentScheme.FasterPayments, AllowedPaymentSchemes.FasterPayments)]
        [InlineData(PaymentScheme.Chaps, AllowedPaymentSchemes.Chaps)]
        [InlineData(PaymentScheme.Bacs, AllowedPaymentSchemes.Bacs | AllowedPaymentSchemes.Chaps | AllowedPaymentSchemes.FasterPayments)]
        [InlineData(PaymentScheme.Chaps, AllowedPaymentSchemes.Chaps | AllowedPaymentSchemes.FasterPayments)]
        [InlineData(PaymentScheme.FasterPayments, AllowedPaymentSchemes.Bacs | AllowedPaymentSchemes.FasterPayments)]
        public void MakePayment_ShouldReturnTrue_WhenAccountIsActive_AndHasCorrectPaymentScheme(PaymentScheme paymentScheme, AllowedPaymentSchemes allowedPaymentSchemes)
        {
            // Arrange
            var paymentService = new PaymentService(_accountDataStoreMock.Object, _loggerMock.Object);
            
            var account = new Account
            {
                AccountNumber = "12345678",
                Balance = 500,
                Status = AccountStatus.Live,
                AllowedPaymentSchemes = allowedPaymentSchemes
            };
            var request = new MakePaymentRequest
            {
                DebtorAccountNumber = "12345678",
                Amount = 100,
                PaymentScheme = paymentScheme
            };
            _accountDataStoreMock.Setup(x => x.GetAccount(request.DebtorAccountNumber)).Returns(account);
            // Act
            var result = paymentService.MakePayment(request);
            // Assert
            Assert.True(result.Success);
        }

        [Theory]
        [InlineData(PaymentScheme.Chaps, AllowedPaymentSchemes.Bacs)]
        [InlineData(PaymentScheme.Bacs, AllowedPaymentSchemes.FasterPayments)]
        [InlineData(PaymentScheme.FasterPayments, AllowedPaymentSchemes.Chaps)]
        [InlineData(PaymentScheme.Bacs, AllowedPaymentSchemes.Chaps | AllowedPaymentSchemes.FasterPayments)]
        [InlineData(PaymentScheme.Chaps, AllowedPaymentSchemes.Bacs | AllowedPaymentSchemes.FasterPayments)]
        public void MakePayment_ShouldReturnFalse_WhenAccountIsActive_AndHasIncorrectPaymentScheme(PaymentScheme paymentScheme, AllowedPaymentSchemes allowedPaymentSchemes)
        {
            // Arrange
            var paymentService = new PaymentService(_accountDataStoreMock.Object, _loggerMock.Object);

            var account = new Account
            {
                AccountNumber = "12345678",
                Balance = 500,
                Status = AccountStatus.Live,
                AllowedPaymentSchemes = allowedPaymentSchemes
            };
            var request = new MakePaymentRequest
            {
                DebtorAccountNumber = "12345678",
                Amount = 100,
                PaymentScheme = paymentScheme
            };
            _accountDataStoreMock.Setup(x => x.GetAccount(request.DebtorAccountNumber)).Returns(account);
            // Act
            var result = paymentService.MakePayment(request);
            // Assert
            Assert.False(result.Success);
        }
    }
}
