using LM.Infrastructure.Data;
using LM.Core.Entities;
using LM.Infrastructure.Repositories;
using LM.Services;
using LM.Services.Interfaces;
using AutoMapper;
using LM.Services.Mapping;
// using Microsoft.AspNetCore.Authentication.JwtBearer;
// using Microsoft.IdentityModel.Tokens;
using System.Text;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

var builder = WebApplication.CreateBuilder(args);

var conn = builder.Configuration.GetConnectionString("DefaultConnection") ?? "Server=MK-FOREVER\\MSSQLSERVER01; Database=LMT; Trusted_Connection=True; MultipleActiveResultSets=true";

builder.Services.AddDbContext<ApplicationDbContext>(options => options.UseSqlServer(conn));

builder.Services.AddAutoMapper(typeof(AutoMapperProfile));

builder.Services.AddScoped<ILicenseRepository, LicenseRepository>();
builder.Services.AddScoped<ILogRepository, LogRepository>();
builder.Services.AddScoped<ILicenseService, LicenseService>();

// JWT authentication disabled for now. Uncomment and configure for production.
/*
// JWT Setup (in production retrieve key from AWS Secrets Manager)
var jwtKey = builder.Configuration["Jwt:Key"] ?? "ReplaceThisWithASecretKey1234567890";
var keyBytes = Encoding.UTF8.GetBytes(jwtKey);

builder.Services.AddAuthentication(options => {
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
}).AddJwtBearer(options => {
    options.RequireHttpsMetadata = false;
    options.SaveToken = true;
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuer = false,
        ValidateAudience = false,
        ValidateIssuerSigningKey = true,
        IssuerSigningKey = new SymmetricSecurityKey(keyBytes)
    };
});
*/

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Ensure database is created at startup
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
    db.Database.EnsureCreated();
}

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseRouting();
// Authentication/Authorization disabled for now
// app.UseAuthentication();
// app.UseAuthorization();

app.MapControllers();

app.Run();
