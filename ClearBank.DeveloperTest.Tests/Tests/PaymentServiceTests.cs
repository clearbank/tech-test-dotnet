using ClearBank.DeveloperTest.Data;
using ClearBank.DeveloperTest.Services;
using ClearBank.DeveloperTest.Types;
using System;
using Xunit;

namespace ClearBank.DeveloperTest.Tests
{
    public class PaymentServiceTests
    {
        private class FakeStore : IAccountDataStore
        {
            public Account Account { get; set; }

            public Account GetAccount(string accountNumber) => Account;

            public void UpdateAccount(Account account) => Account = account;
        }

        private class FakeFactory : IAccountDataStoreFactory
        {
            public FakeStore Store { get; } = new FakeStore();

            public IAccountDataStore Create(string type) => Store;
        }

        [Fact]
        public void Bacs_Fails_When_Account_Null()
        {
            var factory = new FakeFactory();
            factory.Store.Account = null;

            var svc = new PaymentService(factory);

            var req = new MakePaymentRequest { DebtorAccountNumber = "123", Amount = 10m, PaymentScheme = PaymentScheme.Bacs };

            var result = svc.MakePayment(req);

            Assert.False(result.Success);
        }

        [Fact]
        public void FasterPayments_Fails_When_Insufficient_Balance()
        {
            var factory = new FakeFactory();
            factory.Store.Account = new Account { AccountNumber = "123", Balance = 5m, AllowedPaymentSchemes = AllowedPaymentSchemes.FasterPayments };

            var svc = new PaymentService(factory);

            var req = new MakePaymentRequest { DebtorAccountNumber = "123", Amount = 10m, PaymentScheme = PaymentScheme.FasterPayments };

            var result = svc.MakePayment(req);

            Assert.False(result.Success);
        }

        [Fact]
        public void Chaps_Succeeds_When_Live_And_Allowed()
        {
            var factory = new FakeFactory();
            factory.Store.Account = new Account { AccountNumber = "123", Balance = 100m, AllowedPaymentSchemes = AllowedPaymentSchemes.Chaps, Status = AccountStatus.Live };

            var svc = new PaymentService(factory);

            var req = new MakePaymentRequest { DebtorAccountNumber = "123", Amount = 10m, PaymentScheme = PaymentScheme.Chaps };

            var result = svc.MakePayment(req);

            Assert.True(result.Success);
            Assert.Equal(90m, factory.Store.Account.Balance);
        }
    }
}
