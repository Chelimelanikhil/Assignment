using Assignment.Server.BackgroundServices;
using Assignment.Server.Repositories;
using Assignment.Server.Repositories.Interfaces;
using Assignment.Server.Services;
using Assignment.Server.Services.Interfaces;
using Assignment.Server.Validators;
using Dapper;

var builder = WebApplication.CreateBuilder(args);
Dapper.DefaultTypeMap.MatchNamesWithUnderscores = true;

// Add services
builder.Services.AddControllers();

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Repositories
builder.Services.AddScoped<ICustomerRepository, CustomerRepository>();

// Validators
builder.Services.AddScoped<ICustomerValidator, CustomerValidator>();

// Services
builder.Services.AddScoped<ICustomerIngestionService, CustomerIngestionService>();

builder.Services.AddScoped<ICustomerProcessorService, CustomerProcessorService>();

builder.Services.AddHostedService<CustomerProcessorWorker>();
builder.Services.AddScoped<IMasterRepository, MasterRepository>();



builder.Services.AddScoped<IItemRepository, ItemRepository>();

builder.Services.AddScoped<IItemValidator, ItemValidator>();

builder.Services.AddScoped<IItemIngestionService, ItemIngestionService>();

builder.Services.AddScoped<IItemProcessorService, ItemProcessorService>();

builder.Services.AddHostedService<ItemProcessorWorker>();
builder.Services.AddScoped<IDashboardRepository, DashboardRepository>();

builder.Services.AddScoped<IDashboardService, DashboardService>();

var app = builder.Build();

// Configure pipeline
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

// Add when authentication is implemented
// app.UseAuthentication();

app.UseAuthorization();

app.MapControllers();

app.Run();