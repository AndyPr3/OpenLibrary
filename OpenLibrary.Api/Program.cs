using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using OpenLibrary.Api.Extensions;
using OpenLibrary.Api.Middleware;
using OpenLibrary.Application.Interfaces;
using OpenLibrary.Infrastructure.Persistence;
using System;
using System.Text;

var builder = WebApplication.CreateBuilder(args);

// Controllers
builder.Services.AddControllers();

// Swagger + JWT (extensión tuya)
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerWithJwt();

// SQLite InMemory (mantener conexión abierta)
var sqliteConn = new SqliteConnection("DataSource=:memory:");
sqliteConn.Open();

builder.Services.AddDbContext<AppDbContext>(opt =>
{
    opt.UseSqlite(sqliteConn);
});

// DI de tu solución (extensión tuya)
builder.Services.AddOpenLibrary(builder.Configuration);

// JWT Auth
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(opt =>
    {
        opt.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateIssuerSigningKey = true,
            ValidateLifetime = true,

            ValidIssuer = builder.Configuration["Jwt:Issuer"],
            ValidAudience = builder.Configuration["Jwt:Audience"],
            IssuerSigningKey = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(builder.Configuration["Jwt:Key"]!)
            ),

            ClockSkew = TimeSpan.Zero
        };
    });

builder.Services.AddAuthorization();

var app = builder.Build();

// Crear DB y sembrar usuario admin (si usas IUserSeeder)
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    db.Database.EnsureCreated();

    var seeder = scope.ServiceProvider.GetService<IUserSeeder>();
    if (seeder != null)
        await seeder.SeedAsync();
}

// Middleware de errores (ProblemDetails)
app.UseMiddleware<ExceptionHandlingMiddleware>();

if (app.Environment.IsDevelopment())
{
    app.UseDeveloperExceptionPage();
}

// Swagger
app.UseSwagger();
app.UseSwaggerUI();

// Auth
app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();

// Para IntegrationTests con WebApplicationFactory
public partial class Program { }
