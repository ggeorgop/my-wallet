using Microsoft.EntityFrameworkCore;
using WalletApi.Ecb;
using WalletApi.Infrastructure;
using WalletApi.Infrastructure.Persistence;

var builder = WebApplication.CreateBuilder(args);

var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
    ?? "Server=localhost;Database=WalletDb;Trusted_Connection=True;TrustServerCertificate=True";

builder.Services.AddControllers();
builder.Services.AddInfrastructure(connectionString);
builder.Services.AddEcbGateway();

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<WalletDbContext>();
    await db.Database.MigrateAsync();
}

app.UseHttpsRedirection();
app.MapControllers();

app.Run();
