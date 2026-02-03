using ClearBank.DeveloperTest.Types;

namespace ClearBank.DeveloperTest.Data;

using FluentValidation;

public class MakePaymentRequestValidator : AbstractValidator<(MakePaymentRequest request, Account account)>
{
    public MakePaymentRequestValidator()
    {
        RuleLevelCascadeMode = CascadeMode.Stop;

        When(x => x.request.PaymentScheme == PaymentScheme.Bacs, () =>
        {
            RuleFor(x => x.account.AllowedPaymentSchemes)
                .Must(schemes => schemes.HasFlag(AllowedPaymentSchemes.Bacs))
                .WithMessage("Account does not support BACS.");
        });

        When(x => x.request.PaymentScheme == PaymentScheme.FasterPayments, () =>
        {
            RuleFor(x => x.account.AllowedPaymentSchemes)
                .Must(schemes => schemes.HasFlag(AllowedPaymentSchemes.FasterPayments))
                .WithMessage("Account does not support Faster Payments.");

            RuleFor(x => x.account.Balance)
                .GreaterThanOrEqualTo(x => x.request.Amount)
                .WithMessage("Insufficient funds for Faster Payments.");
        });

        When(x => x.request.PaymentScheme == PaymentScheme.Chaps, () =>
        {
            RuleFor(x => x.account.AllowedPaymentSchemes)
                .Must(schemes => schemes.HasFlag(AllowedPaymentSchemes.Chaps))
                .WithMessage("Account does not support CHAPS.");

            RuleFor(x => x.account.Status)
                .Equal(AccountStatus.Live)
                .WithMessage("Account must be Live for CHAPS payments.");
        });
    }
}