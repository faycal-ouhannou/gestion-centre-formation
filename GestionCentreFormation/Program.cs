
using GestionCentreFormation.DataAccess.Repositories;
using GestionCentreFormation.Business.Services;
using GestionCentreFormation.DataAccess.Context;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// ==========================================
// CONFIGURATION RAZOR PAGES
// ==========================================
builder.Services.AddRazorPages();

// ==========================================
// INJECTION DES DEPENDANCES - FORMATIONS
// ==========================================
builder.Services.AddScoped<FormationRepository>();
builder.Services.AddScoped<FormationService>();

// ==========================================
// INJECTION DES DEPENDANCES - SESSIONS (US05)
// ==========================================
builder.Services.AddScoped<SessionFormationRepository>();
builder.Services.AddScoped<SessionFormationService>();

// ==========================================
// INJECTION DES DEPENDANCES - AUTHENTIFICATION
// ==========================================
builder.Services.AddScoped<UtilisateurRepository>();
builder.Services.AddScoped<AuthentificationService>();

// ==========================================
// INJECTION DES DEPENDANCES - INSCRIPTIONS
// ==========================================
builder.Services.AddScoped<InscriptionRepository>();
builder.Services.AddScoped<InscriptionService>();

// ==========================================
// CONFIGURATION MYSQL
// ==========================================
var connectionString = builder.Configuration
    .GetConnectionString("DefaultConnection");

builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseMySql(
        connectionString,
        ServerVersion.AutoDetect(connectionString)
    )
);

// ==========================================
// AUTHENTIFICATION PAR COOKIES
// ==========================================
builder.Services
    .AddAuthentication(options =>
    {
        options.DefaultAuthenticateScheme =
            CookieAuthenticationDefaults.AuthenticationScheme;

        options.DefaultSignInScheme =
            CookieAuthenticationDefaults.AuthenticationScheme;

        options.DefaultChallengeScheme =
            CookieAuthenticationDefaults.AuthenticationScheme;
    })
    .AddCookie(
        CookieAuthenticationDefaults.AuthenticationScheme,
        options =>
        {
            options.LoginPath = "/Compte/Connexion";
            options.AccessDeniedPath = "/Compte/AccesRefuse";

            options.Cookie.Name = "GestionCentreFormation.Auth";
            options.Cookie.HttpOnly = true;
            options.Cookie.SecurePolicy = CookieSecurePolicy.Always;
            options.Cookie.SameSite = SameSiteMode.Lax;

            options.ExpireTimeSpan = TimeSpan.FromMinutes(30);
            options.SlidingExpiration = true;
        }
    );

// ==========================================
// CONFIGURATION DES AUTORISATIONS
// ==========================================
builder.Services.AddAuthorization();

// ==========================================
// CONSTRUCTION DE L'APPLICATION
// ==========================================
var app = builder.Build();

// ==========================================
// DIAGNOSTIC MYSQL
// ==========================================
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider
        .GetRequiredService<ApplicationDbContext>();

    try
    {
        Console.WriteLine("========== DIAGNOSTIC MYSQL ==========");

        Console.WriteLine(
            $"Base utilisée : {db.Database.GetDbConnection().Database}");

        Console.WriteLine(
            $"Serveur utilisé : {db.Database.GetDbConnection().DataSource}");

        int total = db.Inscriptions.Count();

        Console.WriteLine(
            $"Nombre d'inscriptions : {total}");

        Console.WriteLine("======================================");
    }
    catch (Exception ex)
    {
        Console.WriteLine($"Erreur MySQL : {ex.Message}");
    }
}

// ==========================================
// CONFIGURATION HTTP
// ==========================================
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

// ==========================================
// AUTHENTIFICATION ET AUTORISATION
// ==========================================
app.UseAuthentication();
app.UseAuthorization();

// ==========================================
// ROUTES RAZOR PAGES
// ==========================================
app.MapRazorPages();

app.Run();
