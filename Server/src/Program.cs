using Microsoft.EntityFrameworkCore;
using src;
using src.Data;

var builder = WebApplication.CreateBuilder(args);

var config = builder.Configuration;

builder.Services.AddDbContext<DataContext>(opt =>
    opt.UseNpgsql(config.GetConnectionString("Postgres")));

var app = builder.Build();

app.AddEndpoints();

app.Run();