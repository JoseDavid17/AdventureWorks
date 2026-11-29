using AdventureWorks.Application.Products;
using AdventureWorks.Application.Products.Queries.GetProductById;
using AdventureWorks.Infrastructure.Persistence;
using AdventureWorks.Infrastructure.Products;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

var connectionString = builder.Configuration.GetConnectionString("ConexionSQLSERVER") ?? throw new InvalidOperationException(
    "Falta configurar la cadena de conexión 'ConexionSQLSERVER'.");

builder.Services.AddDbContext<AdventureWorksScaffoldedDbContext>(options => options.UseSqlServer(connectionString));

builder.Services.AddScoped<IProductReader, EfProductReader>();

builder.Services.AddMediatR(config => config.RegisterServicesFromAssemblyContaining<GetProductByIdQuery>());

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
