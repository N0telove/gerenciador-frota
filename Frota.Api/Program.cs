using Frota.Api.Endpoints;
using Frota.Infra.Data;
using Microsoft.EntityFrameworkCore;
using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<AppDbContext>(options => options.UseSqlServer(
    builder.Configuration.GetConnectionString("DefaultConnection")));
builder.Services.AddOpenApi();

var app = builder.Build();

app.MapGet("/", () => "Hello World!");


app.MapVeiculoEndpoints();
app.Run();