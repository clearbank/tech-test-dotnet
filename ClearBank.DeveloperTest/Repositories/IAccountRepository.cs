using ClearBank.DeveloperTest.Types;

namespace ClearBank.DeveloperTest.Repositories;

public interface IAccountRepository
{
    Account GetAccount(string accountNumber);
    void UpdateAccount(Account account);
}
