using ClearBank.DeveloperTest.Data;
using System.Configuration;

namespace ClearBank.DeveloperTest.Repositories;

public class AccountRepositoryFactory : IAccountRepositoryFactory
{
    public IAccountRepository Create()
    {
        var dataStoreType = ConfigurationManager.AppSettings["DataStoreType"];
        return dataStoreType == "Backup"
            ? new BackupAccountRepository()
            : new AccountRepository();
    }
}
