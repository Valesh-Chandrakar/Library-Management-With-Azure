using LibraryFunctionApp;
using LibraryWebApi;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);


string sqlConn = KeyVaultHelper.GetSecret("SqlConnectionString");



builder.Services.AddDbContext<LibraryDbContext>(options =>
	options.UseSqlServer(sqlConn));

Console.WriteLine("[Startup] SQL DbContext registered successfully");

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();


builder.Services.AddSwaggerGen();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
	app.UseDeveloperExceptionPage();
}
else
{
	app.UseExceptionHandler("/error");
}

app.UseSwagger();
app.UseSwaggerUI(c => c.SwaggerEndpoint("/swagger/v1/swagger.json", "API V1"));

app.MapGet("/", () => "Library Management System API is running!");

app.UseHttpsRedirection();
app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();