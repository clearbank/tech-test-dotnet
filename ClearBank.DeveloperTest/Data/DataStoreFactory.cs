using Microsoft.Extensions.Options;

namespace ClearBank.DeveloperTest.Data;

public class DataStoreProvider(
    AccountDataStore accountDataStore, 
    BackupAccountDataStore backupAccountDataStore, 
    IOptions<DataStoreOptions> options)
{
    private readonly DataStoreOptions _options = options.Value;
    
    public IDataStore GetDataStore() => _options.BackupType == "Backup" ? backupAccountDataStore : accountDataStore;
}