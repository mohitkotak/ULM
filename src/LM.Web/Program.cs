using LM.Infrastructure.Data;
using LM.Infrastructure.Repositories;
using LM.Services;
using LM.Services.Interfaces;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using LM.Core.Entities;
using AutoMapper;
using LM.Services.Mapping;

var builder = WebApplication.CreateBuilder(args);

// Note: in production retrieve connection via AWS Secrets Manager
var conn = builder.Configuration.GetConnectionString("DefaultConnection") ?? "Server=(localdb)\\mssqllocaldb;Database=LM;Trusted_Connection=True;";

builder.Services.AddDbContext<ApplicationDbContext>(options => options.UseSqlServer(conn));

builder.Services.AddIdentity<ApplicationUser, IdentityRole>(opt => {
    opt.Password.RequireNonAlphanumeric = false;
}).AddEntityFrameworkStores<ApplicationDbContext>().AddDefaultTokenProviders();

builder.Services.AddAutoMapper(typeof(AutoMapperProfile));

builder.Services.AddScoped<ILicenseRepository, LicenseRepository>();
builder.Services.AddScoped<ILogRepository, LogRepository>();
builder.Services.AddScoped<ILicenseService, LicenseService>();

builder.Services.AddControllersWithViews();

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseStaticFiles();
app.UseRouting();
app.UseAuthentication();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
