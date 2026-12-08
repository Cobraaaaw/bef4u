using System.Globalization;
using CtaSupervision.Infrastructure;
using CtaSupervision.Infrastructure.Persistence;
using CtaSupervision.Infrastructure.Security;
using CtaSupervision.Web.Composition;
using CtaSupervision.Web.Endpoints;
using CtaSupervision.Web.Realtime;
using CtaSupervision.Web.Security;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddRazorPages();
builder.Services.AddSignalR();
builder.Services.AddSupervisionSecurity();
builder.Services.AddSupervisionApplication(builder.Configuration);
builder.Services.AddSupervisionInfrastructure(builder.Configuration);

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    app.UseHsts();
}

// Saisies en culture invariante (« 21.5 », format des champs HTML number) ;
// l'affichage est formaté explicitement en français par PointValueFormatter.
app.UseRequestLocalization(options =>
{
    options.DefaultRequestCulture = new(CultureInfo.InvariantCulture);
    options.SupportedCultures = [CultureInfo.InvariantCulture];
    options.SupportedUICultures = [CultureInfo.InvariantCulture];
    options.RequestCultureProviders.Clear();
});

app.UseHttpsRedirection();
app.UseRouting();
app.UseAuthentication();
app.UseAuthorization();

app.MapStaticAssets().AllowAnonymous();
app.MapRazorPages().WithStaticAssets();
app.MapHub<PlantHub>(PlantHub.Route);
app.MapHistoryApi();

await app.Services.InitializeSupervisionDatabaseAsync();
await app.Services.SeedSupervisionUsersAsync();
await app.RunAsync();
