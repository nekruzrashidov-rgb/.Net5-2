using Application.Interfaces;
using Application.Interfaces.IDealerService;
using Application.Interfaces.Repositories;
using Application.Services;
using Infrastructure.Percistense;
using Infrastructure.Percistense.Repositories;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddOpenApi();
builder.Services.AddSwaggerGen();
builder.Services.AddControllers();

builder.Services.AddDbContext<AppDbContext>(opt 
    => opt.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddScoped<ICarRepository, CarRepository>();
builder.Services.AddScoped<IBrandRepository, BrandRepository>();
builder.Services.AddScoped<ICityRepository, CityRepository>();
builder.Services.AddScoped<IDealerRepository, DealerRepository>();

builder.Services.AddScoped<ICarService, CarService>();

builder.Services.AddScoped<IBrandService, BrandService>();

builder.Services.AddScoped<ICityService, CityService>();

builder.Services.AddScoped<IDealerService, DealerService>();


var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.MapControllers();
app.Run();