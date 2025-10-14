using ClearBank.DeveloperTest.Enums;
using ClearBank.DeveloperTest.Types;

namespace ClearBank.DeveloperTest.Validators;

public class FasterPaymentsValidator : IPaymentValidator
{
    public bool Validate(Account account, MakePaymentRequest request)
    {
        if (account == null)
            return false;

        if (!account.AllowedPaymentSchemes.HasFlag(AllowedPaymentSchemes.FasterPayments))
            return false;

        if (account.Balance < request.Amount)
            return false;

        return true;
    }
}
