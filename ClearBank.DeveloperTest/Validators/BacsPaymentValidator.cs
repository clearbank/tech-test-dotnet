using ClearBank.DeveloperTest.Enums;
using ClearBank.DeveloperTest.Types;

namespace ClearBank.DeveloperTest.Validators;
public class BacsPaymentValidator : IPaymentValidator
{
    public bool Validate(Account account, MakePaymentRequest request)
    {
        return account.AllowedPaymentSchemes.HasFlag(AllowedPaymentSchemes.Bacs);
    }
}
