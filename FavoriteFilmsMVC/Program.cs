using Microsoft.EntityFrameworkCore;
using FavoriteFilmsMVC.Models;

namespace FavoriteFilmsMVC;

public class Program
{
    public static void Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);

        builder.Services.AddDbContext<AppDbContext>(options =>
            options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

        builder.Services.AddControllersWithViews();

        // Локализация (frontend): .resx-ресурсы в папке Resources + поддержка культур uk/en/fr
        builder.Services.AddLocalization(options => options.ResourcesPath = "Resources");

        var app = builder.Build();

        if (!app.Environment.IsDevelopment())
        {
            app.UseExceptionHandler("/Home/Error");
            app.UseHsts();
        }

        app.UseHttpsRedirection();
        app.UseRouting();

        // RequestLocalization: выбирает культуру запроса из ?culture=&ui-culture= (QueryStringRequestCultureProvider),
        // сохраняет выбор в cookie (CookieRequestCultureProvider), по умолчанию - украинская
        var supportedCultures = new[] { "uk", "en", "fr" };
        var localizationOptions = new RequestLocalizationOptions()
            .SetDefaultCulture("uk")
            .AddSupportedCultures(supportedCultures)
            .AddSupportedUICultures(supportedCultures);
        app.UseRequestLocalization(localizationOptions);

        app.UseAuthorization();

        app.MapStaticAssets();

        app.MapControllerRoute(
            name: "default",
            pattern: "{controller=Home}/{action=Index}/{id?}");

        using (var scope = app.Services.CreateScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<FavoriteFilmsMVC.Models.AppDbContext>();
            db.Database.EnsureCreated();
        }

        app.Run();
    }
}
