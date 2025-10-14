using System;
using ClearBank.DeveloperTest.Enums;
using ClearBank.DeveloperTest.Repositories;
using ClearBank.DeveloperTest.Types;
using ClearBank.DeveloperTest.Validators;

namespace ClearBank.DeveloperTest.Services
{
    public class PaymentService : IPaymentService
    {
        private readonly IAccountRepositoryFactory _repositoryFactory;

        private static readonly MakePaymentResult Valid = new() { Success = true };
        private static readonly MakePaymentResult NotValid = new() { Success = false };

        public PaymentService(IAccountRepositoryFactory repositoryFactory)
        {
            _repositoryFactory = repositoryFactory;
        }

        public MakePaymentResult MakePayment(MakePaymentRequest request)
        { 
            var repository = _repositoryFactory.Create();
            var account = repository.GetAccount(request.DebtorAccountNumber);

            if (account == null)
                return NotValid;

            var validator = GetValidator(request.PaymentScheme);
            var isValid = validator.Validate(account, request);

            if (!isValid)
                return NotValid;

            account.Balance -= request.Amount;

            repository.UpdateAccount(account);

            return Valid;
        }

        private IPaymentValidator GetValidator(PaymentScheme scheme)
        {
            return scheme switch
            {
                PaymentScheme.Bacs => new BacsPaymentValidator(),
                PaymentScheme.FasterPayments => new FasterPaymentsValidator(),
                PaymentScheme.Chaps => new ChapsPaymentValidator(),
                _ => throw new ArgumentOutOfRangeException(nameof(scheme))
            };
        }
    }
}
