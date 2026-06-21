using Locatic.Application;
using Locatic.Infrastructure;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews();
builder.Services.AddInfrastructure(builder.Configuration.GetConnectionString("Locatic") ?? "Data Source=locatic.db");
builder.Services.AddScoped<ICatalogueService, CatalogueService>();
builder.Services.AddScoped<IVoitureService, VoitureService>();
builder.Services.AddScoped<IClientService, ClientService>();
builder.Services.AddScoped<IReservationService, ReservationService>();
builder.Services.AddScoped<ITableauDeBordService, TableauDeBordService>();

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

using (var scope = app.Services.CreateScope())
{
    var dbContext = scope.ServiceProvider.GetRequiredService<LocaticDbContext>();
    await DatabaseSeeder.InitialiserAsync(dbContext);
}

app.Run();
