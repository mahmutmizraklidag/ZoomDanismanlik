using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using ZoomDanismanlik.Data;
using ZoomDanismanlik.Models;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();
builder.Services.AddDbContext<DatabaseContext>(options =>
{
    options.UseSqlServer(builder.Configuration.GetConnectionString("SqlServer"));
});

builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(x =>
    {
        x.LoginPath = "/Admin/Login";
        x.AccessDeniedPath = "/AccessDenied";
        x.LogoutPath = "/Admin/Logout";
        x.Cookie.Name = "Admin";
        x.Cookie.MaxAge = TimeSpan.FromDays(10);
        x.ExpireTimeSpan = TimeSpan.FromHours(3); // ?? 1 saat oturum süresi
        x.SlidingExpiration = true; // ?? Her iþlemde süre yenilenir
        x.Cookie.IsEssential = true;
        x.Cookie.SameSite = SameSiteMode.Lax; // ?? None yerine Lax önerilir
        x.Cookie.HttpOnly = true;
    });
builder.Services.AddMemoryCache();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/NotFound");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.Use(async (context, next) =>
{
    var db = context.RequestServices.GetRequiredService<DatabaseContext>();
    var cache = context.RequestServices.GetRequiredService<IMemoryCache>();

    DataRequestModel.ClearData();

    var lang = context.Request.Path.StartsWithSegments("/en") ? "En" : "Tr";

    string cacheKey = $"SiteData_{lang}";

    // Cache’ten oku, yoksa DB’den çek
    var cachedData = await cache.GetOrCreateAsync(cacheKey, async entry =>
    {
        entry.AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(20); // 20 dk cache’te tut
        entry.SlidingExpiration = TimeSpan.FromMinutes(5);

        return new
        {
            Services = await db.Services.Where(x => x.Language.ToString() == lang && x.ParentId == 0).AsNoTracking().ToListAsync(),
            About = await db.Abouts.FirstOrDefaultAsync(x => x.Language.ToString() == lang),
            Teams = await db.Teams.Where(x => x.Language.ToString() == lang && x.IsHomePage == true).ToListAsync(),
            SiteSetting = await db.SiteSettings.FirstOrDefaultAsync(x => x.Language.ToString() == lang),
            Blogs = await db.Blogs.Where(x => x.Language.ToString() == lang).ToListAsync(),
            Sliders = await db.Sliders.Where(x => x.Language.ToString() == lang).ToListAsync()
        };
    });

    // Modelle baðla
    DataRequestModel.Services = cachedData.Services;
    DataRequestModel.About = cachedData.About;
    DataRequestModel.Teams = cachedData.Teams;
    DataRequestModel.SiteSetting = cachedData.SiteSetting;
    DataRequestModel.Blogs = cachedData.Blogs;
    DataRequestModel.Sliders = cachedData.Sliders;

    await next(context);
});



app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();
app.UseStatusCodePagesWithReExecute("/Home/NotFound");
app.MapControllerRoute(
           name: "areas",
           pattern: "{area:exists}/{controller=Main}/{action=Index}/{id?}"
         );
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");
app.MapFallbackToController("NotFound", "Home");
app.Run();
