
using GestionCentreFormation.DataAccess.Repositories;
using GestionCentreFormation.Business.Services;
using GestionCentreFormation.DataAccess.Context;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.EntityFrameworkCore;
using GestionCentreFormation.DataAccess.Repositories;
using GestionCentreFormation.Business.Services;

var builder = WebApplication.CreateBuilder(args);

// Configuration de Razor Pages
builder.Services.AddRazorPages();

// Injection des dépendances - Formations
builder.Services.AddScoped<FormationRepository>();
builder.Services.AddScoped<FormationService>();

// Injection des dépendances - Sessions (US05)
builder.Services.AddScoped<SessionFormationRepository>();
builder.Services.AddScoped<SessionFormationService>();

// Injection des dépendances - Authentification
builder.Services.AddScoped<UtilisateurRepository>();
builder.Services.AddScoped<AuthentificationService>();
builder.Services.AddScoped<InscriptionRepository>();
builder.Services.AddScoped<InscriptionService>();

// Configuration de MySQL
var connectionString = builder.Configuration
    .GetConnectionString("DefaultConnection");

builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseMySql(
        connectionString,
        ServerVersion.AutoDetect(connectionString)
    )
);

// Configuration de l'authentification par cookies
builder.Services.AddAuthentication(
    CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.LoginPath = "/Compte/Connexion";
        options.AccessDeniedPath = "/Compte/AccesRefuse";

        options.Cookie.Name = "GestionCentreFormation.Auth";
        options.Cookie.HttpOnly = true;
        options.Cookie.SecurePolicy = CookieSecurePolicy.Always;
        options.Cookie.SameSite = SameSiteMode.Lax;

        options.ExpireTimeSpan = TimeSpan.FromMinutes(30);
        options.SlidingExpiration = true;
    });

// Configuration des autorisations
builder.Services.AddAuthorization();

var app = builder.Build();

// Test de connexion MySQL
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider
        .GetRequiredService<ApplicationDbContext>();

    try
    {
        bool connexion = db.Database.CanConnect();

        Console.WriteLine($"Connexion MySQL : {connexion}");
    }
    catch (Exception ex)
    {
        Console.WriteLine($"Erreur MySQL : {ex.Message}");
    }
}

// Configuration HTTP
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

// Authentification et autorisation
app.UseAuthentication();
app.UseAuthorization();

app.MapRazorPages();

app.Run();
