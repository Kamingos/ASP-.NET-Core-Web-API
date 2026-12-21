using Microsoft.AspNetCore.Authorization;
using Notes.Application;
using Notes.Persistance;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

builder.Services.AddApplication();
builder.Services.AddPersistence(builder.Configuration);

// Разрешаю всё для CORS, т.к это учебное приложение и более строгие политики не нужны тут
builder.Services.AddCors(option => 
    option.AddPolicy("AllowAll", option =>
    {
        option.AllowAnyHeader();
        option.AllowAnyMethod();
        option.AllowAnyOrigin();
    }
));

var app = builder.Build();

app.Services.InitializeDatabase();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseCors("AllowAll"); // Применяем свою политику для CORS

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
