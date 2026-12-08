using System.Globalization;
using System.Text.Encodings.Web;
using System.Text.Unicode;
using FinTrack.Application;
using FinTrack.Web.Resources;
using Microsoft.AspNetCore.Localization;
using Microsoft.Extensions.WebEncoders;

var builder = WebApplication.CreateBuilder(args);

// Lokalizace UI textů z Resources/Language*.resx
builder.Services.AddLocalization();

// Diakritika v HTML bez entit
builder.Services.Configure<WebEncoderOptions>(options =>
    options.TextEncoderSettings = new TextEncoderSettings(UnicodeRanges.All));

builder.Services.AddControllersWithViews()
    .AddDataAnnotationsLocalization(options =>
        options.DataAnnotationLocalizerProvider = (_, factory) => factory.Create(typeof(Language)));

// Aplikační vrstva (registruje i datovou vrstvu)
var connectionString = builder.Configuration.GetConnectionString("FinTrack")
    ?? throw new InvalidOperationException("Connection string 'FinTrack' not found.");
builder.Services.AddApplication(connectionString);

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

app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();

app.Run();
