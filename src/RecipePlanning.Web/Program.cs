using Microsoft.EntityFrameworkCore;
using RecipePlanning.Infrastructure.Data;
using RecipePlanning.Infrastructure.DependencyInjection;
using RecipePlanning.Services.DependencyInjection;

WebApplicationBuilder builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddInfrastructure(builder.Configuration);
builder.Services.AddApplicationServices();

builder.Services.AddRazorPages();

builder.Services.AddEndpointsApiExplorer();

builder.Services.AddControllers();

WebApplication app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

// Настройка статических файлов
app.UseStaticFiles();

// Настройка маршрутизации
app.UseRouting();

app.MapControllers();

app.MapRazorPages();

// Миграция базы данных
RecipePlanningDbContext dbContext = app.Services.CreateScope().ServiceProvider.GetRequiredService<RecipePlanningDbContext>();
await dbContext.Database.MigrateAsync();

await app.RunAsync();