using ClearBank.DeveloperTest.Data;
using ClearBank.DeveloperTest.Types;
using System.Security.Principal;

namespace ClearBank.DeveloperTest.Services
{
    public class PaymentService : IPaymentService
    {
        private readonly IAccountDataStore _accountDataStore;
        private readonly ILogger _logger;
        
        public PaymentService(IAccountDataStore accountDataStore, ILogger<PaymentService> logger)
        {
            _accountDataStore = accountDataStore;
            _logger = logger;
        }

        public MakePaymentResult MakePayment(MakePaymentRequest request)
        {
            Account account = _accountDataStore.GetAccount(request.DebtorAccountNumber);

            var result = new MakePaymentResult();

            result.Success = IsAccountStatusValid(account, request);

            if (result.Success)
            {
                account.Balance -= request.Amount;

                _accountDataStore.UpdateAccount(account);

                _logger.LogInformation($"Payment of {request.Amount} from account {account.AccountNumber} successful.");
            }

            return result;
        }

        private bool IsAccountStatusValid(Account account, MakePaymentRequest request)
        {
            if (account == null)
            {
                return false;
            }
            else {
                if (!account.AllowedPaymentSchemes.HasFlag((AllowedPaymentSchemes)request.PaymentScheme))
                {
                    _logger.LogWarning($"{0} payment scheme not allowed for account {1}.", request.PaymentScheme, account.AccountNumber);
                    return false;
                }

                if (account.Balance < request.Amount)
                {
                    _logger.LogWarning($"Payment failed for account {account.AccountNumber} as the balance is less than the amount");
                    return false;
                }

                if (account.Status != AccountStatus.Live)
                {
                    _logger.LogWarning($"Payment failed as account {account.AccountNumber} is currently disabled");
                    return false;
                }

                //This follows the original logic however I couldn't help feeling that the same logic should apply to all transactions, not just Chaps or Faster Payments,
                //hence why this has been commented out. Would appreciate your thoughts on this.
                //if (account.Status != AccountStatus.Live && request.PaymentScheme == PaymentScheme.Chaps)
                //{
                //    _logger.LogWarning($"Chaps payment failed for account {account.AccountNumber} as the account status is not live");
                //    return false;
                //}
                //else if (account.Balance < request.Amount && request.PaymentScheme == PaymentScheme.FasterPayments)
                //{
                //    _logger.LogWarning($"Faster Payments payment failed for account {account.AccountNumber} as the balance is less than the amount");
                //    return false;
                //}
            }
            return true;
        }
    }
}
