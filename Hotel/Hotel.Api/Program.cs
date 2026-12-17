using System.Text;
using System.Text.Json.Serialization;
using FluentValidation;
using Hotel.Api.ErrorHandling;
using Hotel.Application;
using Hotel.Application.Auth;
using Hotel.Application.Common;
using Hotel.Domen;
using Hotel.Application.Repozitorijumi;
using Hotel.Infrastructure;
using Hotel.Infrastructure.Servisi;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;

var builder = WebApplication.CreateBuilder(args);

//  Pristup podacima 
builder.Services.AddDbContext<HotelContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("HotelDb"))
        .LogTo(Console.WriteLine, LogLevel.Information) 
        .EnableSensitiveDataLogging());
builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();

// CQRS  + validacija 
builder.Services.AddValidatorsFromAssemblyContaining<ApplicationAssembly>();
builder.Services.AddMediatR(cfg =>
{
    cfg.RegisterServicesFromAssemblyContaining<ApplicationAssembly>();
    cfg.AddOpenBehavior(typeof(ValidationBehavior<,>)); 
});

// Web API
builder.Services.AddExceptionHandler<GlobalExceptionHandler>();
builder.Services.AddProblemDetails();
builder.Services.AddControllers()
    .AddJsonOptions(o => o.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter())); // "Slobodna" umesto 0
builder.Services.AddOpenApi();

//  Identity + JWT 
var jwt = builder.Configuration.GetSection("Jwt").Get<JwtPodesavanja>()!; 
builder.Services.AddSingleton(jwt);
builder.Services.AddScoped<IJwtService, JwtTokenService>(); 

builder.Services.AddIdentityCore<Zaposleni>(c =>
{
    c.Password.RequireDigit = false;
    c.Password.RequireNonAlphanumeric = false;
    c.Password.RequireUppercase = false;
})
.AddRoles<IdentityRole>()
.AddEntityFrameworkStores<HotelContext>();

builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(opt =>
    {
        opt.MapInboundClaims = false; 
        opt.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = false,
            ValidateAudience = false,
            ValidateIssuerSigningKey = true,
            ValidateLifetime = true,
            ClockSkew = TimeSpan.Zero,
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwt.Kljuc)),
            NameClaimType = "name",
            RoleClaimType = "role"
        };
    });
builder.Services.AddAuthorization();

var app = builder.Build();

// Migracije + pocetni podaci 
using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<HotelContext>();
    var userManager = scope.ServiceProvider.GetRequiredService<UserManager<Zaposleni>>();
    var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();
    await PocetniPodaci.PopuniAsync(context, userManager, roleManager);
}

app.UseExceptionHandler();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();
app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();
