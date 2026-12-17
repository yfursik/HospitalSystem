using HospitalSystem.Application.Services;
using HospitalSystem.Domain.Interfaces;
using HospitalSystem.Infrastructure.Database;
using Microsoft.EntityFrameworkCore;
using System.Text;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.IdentityModel.Tokens;
using System.Text.Json.Serialization;
using HospitalSystem.Application.Interfaces;
using HospitalSystem.Infrastructure.Services;

var builder = WebApplication.CreateBuilder(args);

// Konfigurace ASP.NET Core Identity (uživatelé, role, pravidla pro hesla)
builder.Services.AddIdentity<IdentityUser, IdentityRole>(options =>
    {
        options.Password.RequireDigit = true;
        options.Password.RequiredLength = 6;
        options.Password.RequireNonAlphanumeric = false;
        options.Password.RequireUppercase = false;
    })
    .AddEntityFrameworkStores<ApplicationDbContext>()
    .AddDefaultTokenProviders();

// Cookie autentizace pro MVC administraci: nepřihlášený uživatel nebo uživatel bez oprávnění
// je přesměrován na přihlašovací stránku
builder.Services.ConfigureApplicationCookie(options =>
{
    options.LoginPath = "/Admin/Account/Login";
    options.AccessDeniedPath = "/Admin/Account/Login";
});

// Konfigurace JWT autentizace – JWT je výchozí schéma pro REST API;
// Admin Area si cookie schéma volí explicitně v atributu [Authorize]
var jwtKey = builder.Configuration["Jwt:Key"]!;
builder.Services.AddAuthentication(options =>
    {
        options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
        options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
    })
    .AddJwtBearer(options =>
    {
        // Ověřujeme vydavatele, příjemce, dobu platnosti i podpis tokenu
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            ValidIssuer = builder.Configuration["Jwt:Issuer"],
            ValidAudience = builder.Configuration["Jwt:Audience"],
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey))
        };
    });

// Kontrolery pro REST API i MVC views (Admin Area)
builder.Services.AddControllersWithViews()
    .AddJsonOptions(options =>
    {
        // IgnoreCycles zabrání nekonečnému zacyklení při serializaci navigačních vlastností
        options.JsonSerializerOptions.ReferenceHandler = ReferenceHandler.IgnoreCycles;
    });



// DI: registrace aplikačních služeb (Scoped = jedna instance na HTTP požadavek)
builder.Services.AddScoped<IDoctorService, DoctorService>();
builder.Services.AddScoped<IDepartmentService, DepartmentService>();
builder.Services.AddScoped<IAppointmentService, AppointmentService>();
builder.Services.AddScoped<IMedicalRecordService, MedicalRecordService>();
builder.Services.AddScoped<IAuthService, AuthService>();

// CORS: povolíme požadavky z lokálního Vue frontendu
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowFrontend", policy =>
    {
        policy.WithOrigins("http://localhost:5174") // Výchozí port lokálního serveru Vite
            .AllowAnyHeader()
            .AllowAnyMethod();
    });
});

// DI: registrace generického Repository a služeb
builder.Services.AddScoped(typeof(HospitalSystem.Domain.Interfaces.IRepository<>), typeof(HospitalSystem.Infrastructure.Repositories.Repository<>));
builder.Services.AddScoped<IPatientService, HospitalSystem.Application.Services.PatientService>();

// Připojení k databázi MySQL
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseMySql(connectionString, ServerVersion.AutoDetect(connectionString)));

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();
app.UseCors("AllowFrontend");

// Pořadí je důležité: nejprve autentizace (kdo je uživatel), potom autorizace (co smí)
app.UseAuthentication();
app.UseAuthorization();

// Mapování API kontrolerů (atributové směrování)
app.MapControllers();

// Směrování pro MVC Admin Area (např. /Admin/Departments)
app.MapControllerRoute(
    name: "areas",
    pattern: "{area:exists}/{controller=Departments}/{action=Index}/{id?}");

app.Run();