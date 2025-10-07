using ClearBank.DeveloperTest.Services;
using ClearBank.DeveloperTest.Data;
using ClearBank.DeveloperTest.Types;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddLogging();

bool useBackupDataStore = (bool)builder.Configuration.GetValue(typeof(bool), "UseBackupDataStore");
if (useBackupDataStore)
{
    builder.Services.AddSingleton<IAccountDataStore, BackupAccountDataStore>();
}
else
{
    builder.Services.AddSingleton<IAccountDataStore, AccountDataStore>();
}

builder.Services.AddScoped<IPaymentService, PaymentService>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
