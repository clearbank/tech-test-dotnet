using ClearBank.DeveloperTest.Enums;
using ClearBank.DeveloperTest.Types;

namespace ClearBank.DeveloperTest.Validators;

public class ChapsPaymentValidator : IPaymentValidator
{
    public bool Validate(Account account, MakePaymentRequest request)
    {
        if (account == null)
            return false;

        if (!account.AllowedPaymentSchemes.HasFlag(AllowedPaymentSchemes.Chaps))
            return false;

        if (account.Status != AccountStatus.Live)
            return false;

        return true;
    }
}
