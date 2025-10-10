using ClearBank.DeveloperTest.Data;
using ClearBank.DeveloperTest.Types;
using System.Configuration;

namespace ClearBank.DeveloperTest.Services
{
    public class PaymentService : IPaymentService
    {
        private readonly IAccountDataStoreFactory _factory;

        // Default constructor preserves original behavior
        public PaymentService() : this(new AccountDataStoreFactory()) { }

        // Allow injection for testability
        public PaymentService(IAccountDataStoreFactory factory)
        {
            _factory = factory;
        }

        public MakePaymentResult MakePayment(MakePaymentRequest request)
        {
            var dataStoreType = ConfigurationManager.AppSettings["DataStoreType"];

            var accountStore = _factory.Create(dataStoreType);
            var account = accountStore.GetAccount(request.DebtorAccountNumber);

            var result = new MakePaymentResult { Success = true };

            switch (request.PaymentScheme)
            {
                case PaymentScheme.Bacs:
                    if (account == null || !account.AllowedPaymentSchemes.HasFlag(AllowedPaymentSchemes.Bacs))
                    {
                        result.Success = false;
                    }
                    break;

                case PaymentScheme.FasterPayments:
                    if (account == null || !account.AllowedPaymentSchemes.HasFlag(AllowedPaymentSchemes.FasterPayments) || account.Balance < request.Amount)
                    {
                        result.Success = false;
                    }
                    break;

                case PaymentScheme.Chaps:
                    if (account == null || !account.AllowedPaymentSchemes.HasFlag(AllowedPaymentSchemes.Chaps) || account.Status != AccountStatus.Live)
                    {
                        result.Success = false;
                    }
                    break;
            }

            if (result.Success)
            {
                account.Balance -= request.Amount;
                accountStore.UpdateAccount(account);
            }

            return result;
        }
    }
}
