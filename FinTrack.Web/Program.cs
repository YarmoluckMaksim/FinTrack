using System.Globalization;
using System.Text.Encodings.Web;
using System.Text.Unicode;
using FinTrack.Application;
using FinTrack.Application.Auth;
using FinTrack.Web.Authentication;
using FinTrack.Web.Resources;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Localization;
using Microsoft.AspNetCore.Mvc.Authorization;
using Microsoft.Extensions.WebEncoders;

var builder = WebApplication.CreateBuilder(args);

// Lokalizace UI textů z Resources/Language*.resx
builder.Services.AddLocalization();

// Diakritika v HTML bez entit
builder.Services.Configure<WebEncoderOptions>(options =>
    options.TextEncoderSettings = new TextEncoderSettings(UnicodeRanges.All));

// Všechny stránky jen pro přihlášené; výjimky přes [AllowAnonymous]
builder.Services.AddControllersWithViews(options => options.Filters.Add(new AuthorizeFilter()))
    .AddDataAnnotationsLocalization(options =>
        options.DataAnnotationLocalizerProvider = (_, factory) => factory.Create(typeof(Language)));

// Aplikační vrstva (registruje i datovou vrstvu)
var connectionString = builder.Configuration.GetConnectionString("FinTrack")
    ?? throw new InvalidOperationException("Connection string 'FinTrack' not found.");
builder.Services.AddApplication(connectionString);

// Cookie autentizace (bez ASP.NET Identity)
builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.LoginPath = "/Auth/Login";
        options.LogoutPath = "/Auth/Logout";
        options.AccessDeniedPath = "/Auth/Login";
        options.Cookie.Name = "FinTrack.Auth";
        options.Cookie.HttpOnly = true;
        options.Cookie.SameSite = SameSiteMode.Lax;
        options.ExpireTimeSpan = TimeSpan.FromDays(14);
        options.SlidingExpiration = true;
        options.Events.OnValidatePrincipal = UserPrincipalValidator.ValidateAsync;
    });

builder.Services.AddHttpContextAccessor();
builder.Services.AddScoped<ICurrentUser, HttpCurrentUser>();

var app = builder.Build();

// Vytvoření a naplnění databáze
app.Services.InitializeDatabase();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

// Výchozí kultura cs-CZ; jazyk prohlížeče se ignoruje
var supportedCultures = new[] { new CultureInfo("cs-CZ"), new CultureInfo("en-US") };
var localizationOptions = new RequestLocalizationOptions
{
    DefaultRequestCulture = new RequestCulture("cs-CZ"),
    SupportedCultures = supportedCultures,
    SupportedUICultures = supportedCultures
};
localizationOptions.RequestCultureProviders = localizationOptions.RequestCultureProviders
    .Where(p => p is not AcceptLanguageHeaderRequestCultureProvider)
    .ToList();
app.UseRequestLocalization(localizationOptions);

app.UseHttpsRedirection();
app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();

app.Run();
