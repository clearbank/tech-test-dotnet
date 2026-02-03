using System;
using ClearBank.DeveloperTest.Data;
using ClearBank.DeveloperTest.Types;
using FluentValidation;
using Microsoft.Extensions.Logging;

namespace ClearBank.DeveloperTest.Services;

public class PaymentService(
    DataStoreProvider dataStoreProvider,
    ILogger<PaymentService> logger,
    IValidator<(MakePaymentRequest request, Account account)> validator) : IPaymentService
{
    private readonly IDataStore _dataStore = dataStoreProvider.GetDataStore();

    public MakePaymentResult MakePayment(MakePaymentRequest request)
    {
        var account = _dataStore.GetAccount(request.DebtorAccountNumber);
        if (account == null)
        {
            // Only log if 'DebtorAccountNumber' not sensitive, can't change signature so would need to emit some telemetry here
            logger.LogWarning("Could not find account with account number '{AccountNumber}'", request.DebtorAccountNumber);
            return MakePaymentResult.FailedResult;
        }

        var validationResult = validator.Validate((request, account));

        if (!validationResult.IsValid)
        {
            return MakePaymentResult.FailedResult; 
        }

        account.DeprecateBalance(request.Amount);
        _dataStore.UpdateAccount(account);

        return MakePaymentResult.SuccessResult;
    }
}