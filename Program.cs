using EquipoManolo.Models;
using EquipoManolo.Services;
using EquipoManolo.Services.Interfaces;

var builder = WebApplication.CreateBuilder(args);

builder.Services.Configure<YoutubeSettings>(builder.Configuration.GetSection("YoutubeSettings"));

builder.Services.AddScoped<IRedSocialServices, YoutubeServices>();

builder.Services.AddControllersWithViews();

var app = builder.Build();


app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();