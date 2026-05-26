

using LibraryFunctionApp;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Azure.Functions.Worker.Builder;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

var builder = FunctionsApplication.CreateBuilder(args);
builder.ConfigureFunctionsWebApplication();
builder.Services
    .AddApplicationInsightsTelemetryWorkerService()
    .ConfigureFunctionsApplicationInsights();




 string sqlConn = FunctionKeyVaultHelper.GetSecret("SqlConnectionString");

    builder.Services.AddDbContext<LibraryDbContext>(options =>options.UseSqlServer(sqlConn));

    Console.WriteLine("[Startup] SQL DbContext registered successfully");

builder.Build().Run();
