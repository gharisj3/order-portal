using Microsoft.EntityFrameworkCore;
using OrderPortal.Api.Data;
using OrderPortal.Api.Safety;

var builder = WebApplication.CreateBuilder(args);

if (!builder.Environment.IsEnvironment("Testing"))
{
    var orderPortalConnectionString = builder.Configuration.GetConnectionString("OrderPortal");
    if (string.IsNullOrWhiteSpace(orderPortalConnectionString))
    {
        throw new InvalidOperationException(
            "Connection string 'OrderPortal' is not configured. Set it with: " +
            "dotnet user-secrets set \"ConnectionStrings:OrderPortal\" \"<your connection string>\"");
    }

    PracticeDatabaseGuard.EnsurePracticeDatabase(orderPortalConnectionString);

    builder.Services.AddDbContext<OrderPortalDbContext>(options =>
        options.UseSqlServer(orderPortalConnectionString, sql => sql.UseCompatibilityLevel(150)));
}

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
