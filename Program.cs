using System.Threading.Tasks.Dataflow;
using Microsoft.EntityFrameworkCore;
using PinyaProject.Data;
using PinyaProject.Models;
using PinyaProject.Models.Repositories;
using PinyaProject.Models.Repositories.Interfaces;
using PinyaProject.Services;
using PinyaProject.Services.Interfaces;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();


builder.Services.AddDbContext<PrimaryDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DatabaseConnection") ?? throw new InvalidOperationException("Database connection not found"),
        sqlOptions => sqlOptions.EnableRetryOnFailure()));

builder.Services.AddScoped<ICarRepository, CarEfRepository>();
builder.Services.AddScoped<ICarService, CarService>();

builder.Services.AddAutoMapper(cfg =>
{
    cfg.CreateMap<Car, Car>();
});

builder.Services.AddHttpContextAccessor();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();

app.UseRouting();

app.MapStaticAssets();

app.MapControllers();


app.Run();