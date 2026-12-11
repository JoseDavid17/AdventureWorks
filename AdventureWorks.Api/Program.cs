using AdventureWorks.Application.Common.Interfaces;
using AdventureWorks.Application.Production;
using AdventureWorks.Application.Production.Queries.GetProductById;
using AdventureWorks.Infrastructure.Persistence;
using AdventureWorks.Infrastructure.Production;
using AdventureWorks.Infrastructure.Services;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

var connectionString = builder.Configuration.GetConnectionString("ConexionSQLSERVER");

builder.Services.AddDbContext<AdventureWorksScaffoldedDbContext>(options => options.UseSqlServer(connectionString));

builder.Services.AddScoped<IProductionReader, EfProductionReader>();
builder.Services.AddScoped<IProductionWriter, EfProductionWriter>();
builder.Services.AddScoped<IIdempotencyService, EfIdempotencyService>();

builder.Services.AddMediatR(cfg =>
    cfg.RegisterServicesFromAssembly(typeof(GetProductByIdQuery).Assembly));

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
