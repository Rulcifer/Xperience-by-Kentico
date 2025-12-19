using Kentico.Content.Web.Mvc.Routing;
using Kentico.PageBuilder.Web.Mvc;
using Kentico.Web.Mvc;
using Kickstart;
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;

// [WAJIB] Namespace
using System; 
using CMS.Membership;
using Microsoft.AspNetCore.Identity;
using Kentico.Membership;
using Kentico.Activities.Web.Mvc;
using Kentico.OnlineMarketing.Web.Mvc;

var builder = WebApplication.CreateBuilder(args);

// 1. Enable desired Kentico Xperience features
// 1. Enable desired Kentico Xperience features
builder.Services.AddKentico(features =>
{
    features.UsePageBuilder(new PageBuilderOptions
    {
        ContentTypeNames = new[] {
            LandingPage.CONTENT_TYPE_NAME,
        }
    });
    
    // [HARI INI]: Kita aktifkan Activity Tracking
    features.UseActivityTracking(); 
    
    features.UseWebPageRouting();
    features.UseEmailStatisticsLogging();
    features.UseEmailMarketing();
});

// 2. Registrasi Identity Service (USER ONLY MODE)
// Kita aktifkan Cookie Scheme secara manual agar Login berfungsi
builder.Services.AddAuthentication(options => 
{
    options.DefaultScheme = IdentityConstants.ApplicationScheme;
    options.DefaultSignInScheme = IdentityConstants.ExternalScheme;
})
.AddIdentityCookies(); 

// [PERUBAHAN UTAMA]: Gunakan 'AddIdentityCore' (Tanpa Role)
// Ini tidak akan meminta RoleStore, jadi error Anda akan hilang.
var identityBuilder = builder.Services.AddIdentityCore<ApplicationUser>(options =>
{
    options.Password.RequireDigit = false;
    options.Password.RequireLowercase = false;
    options.Password.RequireNonAlphanumeric = false;
    options.Password.RequireUppercase = false;
    options.Password.RequiredLength = 4;
    options.User.RequireUniqueEmail = true;
});

// Sambungkan Store User Kentico
identityBuilder.AddUserStore<ApplicationUserStore<ApplicationUser>>();
identityBuilder.AddSignInManager<SignInManager<ApplicationUser>>();
identityBuilder.AddUserManager<UserManager<ApplicationUser>>();

// Mapping Interface User Store secara manual (Wajib di V30)
builder.Services.AddScoped<IUserStore<ApplicationUser>, ApplicationUserStore<ApplicationUser>>();

// Konfigurasi Cookie Path
builder.Services.ConfigureApplicationCookie(options =>
{
    options.LoginPath = "/Account/Login";
    options.LogoutPath = "/Account/Logout";
    options.AccessDeniedPath = "/Account/Login";
    options.ExpireTimeSpan = TimeSpan.FromDays(14);
    options.SlidingExpiration = true;
});

builder.Services.AddAuthorization();
builder.Services.AddControllersWithViews();

var app = builder.Build();

app.InitKentico();

app.UseStaticFiles();
app.UseCookiePolicy();

// Urutan Middleware:
app.UseAuthentication();
app.UseAuthorization();

app.UseKentico();

// Routing Standar MVC
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Kentico().MapRoutes();

app.Run();