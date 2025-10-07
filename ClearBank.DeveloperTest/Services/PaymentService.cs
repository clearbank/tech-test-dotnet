using ClearBank.DeveloperTest.Data;
using ClearBank.DeveloperTest.Types;

namespace ClearBank.DeveloperTest.Services
{
    public class PaymentService : IPaymentService
    {
        private readonly IAccountDataStore _accountDataStore;
        
        public PaymentService(IAccountDataStore accountDataStore)
        {
            _accountDataStore = accountDataStore;
        }

        public MakePaymentResult MakePayment(MakePaymentRequest request)
        {
            Account account = _accountDataStore.GetAccount(request.DebtorAccountNumber);

            var result = new MakePaymentResult();

            result.Success = true;
            if (account == null)
            {
                result.Success = false;
                return result;
            }
            else
            {
                switch (request.PaymentScheme)
                {
                    case PaymentScheme.Bacs:
                        if (!IsPaymentSchemeAllowed(account.AllowedPaymentSchemes, PaymentScheme.Bacs))
                        {
                            result.Success = false;
                            return result;
                        }
                        break;

                    case PaymentScheme.FasterPayments:
                        if (!IsPaymentSchemeAllowed(account.AllowedPaymentSchemes, PaymentScheme.FasterPayments) || account.Balance < request.Amount)
                        {
                            result.Success = false;
                            return result;
                        }
                        break;

                    case PaymentScheme.Chaps:
                        if (!IsPaymentSchemeAllowed(account.AllowedPaymentSchemes, PaymentScheme.Chaps) || account.Status != AccountStatus.Live)
                        {
                            result.Success = false;
                            return result;
                        }
                        break;
                    //Add default case to handle unexpected PaymentScheme values
                    default: 
                        result.Success = false;
                        return result;
                }
            }

            if (result.Success)
            {
                account.Balance -= request.Amount;

                _accountDataStore.UpdateAccount(account);
            }

            return result;
        }

        private bool IsPaymentSchemeAllowed(AllowedPaymentSchemes accountSchemes, PaymentScheme paymentScheme)
        {
            return accountSchemes.HasFlag((AllowedPaymentSchemes)paymentScheme);
        }
    }
}
