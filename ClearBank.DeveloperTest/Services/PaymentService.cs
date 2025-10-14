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

        public PaymentService(IAccountRepositoryFactory repositoryFactory)
        {
            _repositoryFactory = repositoryFactory;
        }

        public MakePaymentResult MakePayment(MakePaymentRequest request)
        {
            var result = new MakePaymentResult();

            var repository = _repositoryFactory.Create();
            var account = repository.GetAccount(request.DebtorAccountNumber);

            var validator = GetValidator(request.PaymentScheme);
            result.Success = validator.Validate(account, request);

            if (!result.Success)
                return result;

            account.Balance -= request.Amount;

            repository.UpdateAccount(account);

            return result;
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
