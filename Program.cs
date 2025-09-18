using CelebrationPortal.API.Data;
using CelebrationPortal.API.Helpers;
using CelebrationPortal.API.Services;
using CelebrationPortal.API.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using System.Text;
using Hangfire;
using Hangfire.MemoryStorage;
using Microsoft.AspNetCore.Identity;
using System.Security.Claims;


var builder = WebApplication.CreateBuilder(args);

// === CONFIGURE DATABASE ===
builder.Services.AddDbContext<CelebrationDbContext>(options =>
    options.UseMySql(
        builder.Configuration.GetConnectionString("DefaultConnection"),
        ServerVersion.AutoDetect(builder.Configuration.GetConnectionString("DefaultConnection"))
    )
);

// === REGISTER SERVICES ===
builder.Services.AddScoped<IAdminService, AdminServiceImpl>();
builder.Services.AddScoped<IEmployeeService, EmployeeServiceImpl>();
builder.Services.AddScoped<IHrService, HrServiceImpl>();
builder.Services.AddScoped<IWishService, WishServiceImpl>();
builder.Services.AddScoped<IPasswordHasher<Employee>, PasswordHasher<Employee>>(); // for hashing passwords
builder.Services.AddScoped<ActivityLogger>();

builder.Services.AddSingleton<MailService>();  // for sending emails
builder.Services.AddSingleton<JwtHelper>();    // for generating JWT tokens

// === HANGFIRE ===
builder.Services.AddHangfire(config => config.UseMemoryStorage());
builder.Services.AddHangfireServer();

// === CORS ===
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll",
        b => b.AllowAnyOrigin()
              .AllowAnyMethod()
              .AllowAnyHeader());
});

// === JWT Authentication ===
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            ValidIssuer = builder.Configuration["Jwt:Issuer"],
            ValidAudience = builder.Configuration["Jwt:Audience"],
            IssuerSigningKey = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(builder.Configuration["Jwt:Key"])),
            RoleClaimType = ClaimTypes.Role,
            NameClaimType = ClaimTypes.Name
        };
    });
 

// === CONTROLLERS + SWAGGER ===
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// === BUILD APP ===
var app = builder.Build();

// === MIDDLEWARE PIPELINE ===
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseCors("AllowAll");
app.UseAuthentication();
app.UseAuthorization();

app.UseHangfireDashboard();

// === HANGFIRE JOB ===
RecurringJob.AddOrUpdate<IWishService>(
   "send-daily-celebrations",
   service => service.SendDailyCelebrationMailsAsync(),
   "0 7 * * *"
);

app.MapControllers();
app.Run();
