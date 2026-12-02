using Api.Endpoints;
using Core.Abstractions;
using Infrastructure;
using Infrastructure.Persistence;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

// 1. Налаштування шляху до файлу бази даних SQLite
var raw = builder.Configuration.GetConnectionString("AppDb") ?? "Data Source=data/app.db";
var csb = new SqliteConnectionStringBuilder(raw);
if (!Path.IsPathRooted(csb.DataSource))
{
    var full = Path.Combine(builder.Environment.ContentRootPath, csb.DataSource);
    Directory.CreateDirectory(Path.GetDirectoryName(full)!);
    csb.DataSource = full;
}

// 2. Реєстрація бази даних та нового сховища (замість InMemoryCatalogStore)
builder.Services.AddDbContext<AppDbContext>(o => o.UseSqlite(csb.ConnectionString));
builder.Services.AddScoped<ICatalogStore, EfCatalogStore>();

builder.Services.AddOpenApi();

var app = builder.Build();

// 3. Автоматичне створення/оновлення таблиць при старті в режимі розробки
using (var scope = app.Services.CreateScope())
{
    if (app.Environment.IsDevelopment())
        scope.ServiceProvider.GetRequiredService<AppDbContext>().Database.Migrate();
}

// 4. Налаштування Scalar UI та маршрутів (залиш як було в 10-й лабораторній)
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference();
}

app.MapProducts(); // або твій метод мапінгу маршрутів з Api.Endpoints

app.Run();
