////var builder = WebApplication.CreateBuilder(args);

////builder.Services.AddControllersWithViews();

////// Cookie authentication
////builder.Services.AddAuthentication("Cookies")
////    .AddCookie("Cookies", options =>
////    {
////        options.LoginPath = "/Account/Login";
////        options.LogoutPath = "/Account/Logout";
////        options.AccessDeniedPath = "/Account/AccessDenied";
////        options.ExpireTimeSpan = TimeSpan.FromHours(8);
////        options.SlidingExpiration = true;
////    });

////// HttpClient for API calls
////builder.Services.AddHttpClient("ApiClient", client =>
////{
////    client.BaseAddress = new Uri(builder.Configuration["ApiBaseUrl"]);
////    client.DefaultRequestHeaders.Accept.Add(
////        new System.Net.Http.Headers.MediaTypeWithQualityHeaderValue("application/json"));
////});

////var app = builder.Build();

////app.UseHttpsRedirection();
////app.UseStaticFiles();
////app.UseRouting();

////app.UseAuthentication();
////app.UseAuthorization();


////app.MapControllerRoute(
////    name: "default",
////    pattern: "{controller=Account}/{action=Login}/{id?}");
////app.Run();


////using Microsoft.AspNetCore.Authentication.Cookies;
////using Microsoft.AspNetCore.Authorization;
////using Microsoft.AspNetCore.Mvc.Authorization;

////var builder = WebApplication.CreateBuilder(args);

////builder.Services.AddControllersWithViews(options =>
////{
////    var policy = new AuthorizationPolicyBuilder()
////        .RequireAuthenticatedUser()
////        .Build();
////    options.Filters.Add(new AuthorizeFilter(policy)); // All pages require login by default
////});

////builder.Services.AddAuthentication("Cookies")
////    .AddCookie("Cookies", options =>
////    {
////        options.LoginPath = "/Account/Login";
////        options.LogoutPath = "/Account/Logout";
////        options.ExpireTimeSpan = TimeSpan.FromHours(8);
////        options.SlidingExpiration = true;
////    });

////builder.Services.AddHttpClient("ApiClient", client =>
////{
////    client.BaseAddress = new Uri(builder.Configuration["ApiBaseUrl"]);
////    client.DefaultRequestHeaders.Accept.Add(new System.Net.Http.Headers.MediaTypeWithQualityHeaderValue("application/json"));
////});

////var app = builder.Build();

////app.UseHttpsRedirection();
////app.UseStaticFiles();
////app.UseRouting();

////app.UseAuthentication();
////app.UseAuthorization();

////app.MapControllerRoute(
////    name: "default",
////    pattern: "{controller=Account}/{action=Login}/{id?}");

////app.Run();



////using Microsoft.AspNetCore.Authentication.Cookies;
////using Microsoft.AspNetCore.Authorization;
////using Microsoft.AspNetCore.Mvc.Authorization;

////var builder = WebApplication.CreateBuilder(args);

////// Enforce auth globally
////builder.Services.AddControllersWithViews(options =>
////{
////    var policy = new AuthorizationPolicyBuilder()
////        .RequireAuthenticatedUser()
////        .Build();
////    options.Filters.Add(new AuthorizeFilter(policy));
////});

////// Cookie authentication
////builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
////    .AddCookie(options =>
////    {
////        options.LoginPath = "/Account/Login";
////        options.LogoutPath = "/Account/Logout";

////        options.ExpireTimeSpan = TimeSpan.FromMinutes(60);
////        options.SlidingExpiration = true;
////    });

////// Session (optional)
////builder.Services.AddSession(options =>
////{
////    options.IdleTimeout = TimeSpan.FromHours(8);
////    options.Cookie.HttpOnly = true;
////    options.Cookie.IsEssential = true;
////});

////// HttpClient to call your API
////builder.Services.AddHttpClient("ApiClient", client =>
////{
////    // Load from configuration OR use default fallback
////    var baseUrl = builder.Configuration["ApiBaseUrl"]
////                  ?? "https://localhost:7293/";  // <-- change to your API port

////    client.BaseAddress = new Uri(baseUrl);
////    client.DefaultRequestHeaders.Accept.Add(
////        new System.Net.Http.Headers.MediaTypeWithQualityHeaderValue("application/json"));
////});
////var app = builder.Build();

////app.UseHttpsRedirection();
////app.UseStaticFiles();
////app.UseRouting();

////app.UseAuthentication();

////app.UseSession();

////app.UseAuthentication(); // ✅ Important
////app.UseAuthorization();

////app.MapControllerRoute(
////    name: "default",
////    pattern: "{controller=Account}/{action=Login}/{id?}");

////app.Run();











////using Microsoft.AspNetCore.Authentication.Cookies;
////using Microsoft.AspNetCore.Authorization;
////using Microsoft.AspNetCore.Mvc.Authorization;
////using Microsoft.AspNetCore.HttpOverrides;

////var builder = WebApplication.CreateBuilder(args);

////// Enforce auth globally
////builder.Services.AddControllersWithViews(options =>
////{
////    var policy = new AuthorizationPolicyBuilder()
////        .RequireAuthenticatedUser()
////        .Build();
////    options.Filters.Add(new AuthorizeFilter(policy));
////});

////// Cookie authentication (PATHBASE AWARE)
////builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
////    .AddCookie(options =>
////    {
////        options.LoginPath = "/erp/Account/Login";
////        options.LogoutPath = "/erp/Account/Logout";
////        options.AccessDeniedPath = "/erp/Account/AccessDenied";

////        options.Cookie.Path = "/erp"; 
////        options.ExpireTimeSpan = TimeSpan.FromMinutes(60);
////        options.SlidingExpiration = true;
////    });

////// Session
////builder.Services.AddSession(options =>
////{
////    options.IdleTimeout = TimeSpan.FromHours(8);
////    options.Cookie.HttpOnly = true;
////    options.Cookie.IsEssential = true;
////    options.Cookie.Path = "/erp"; 
////});

////// HttpClient
////builder.Services.AddHttpClient("ApiClient", client =>
////{
////    var baseUrl = builder.Configuration["ApiBaseUrl"]
////                  ?? "https://localhost:7293/";

////    client.BaseAddress = new Uri(baseUrl);
////    client.DefaultRequestHeaders.Accept.Add(
////        new System.Net.Http.Headers.MediaTypeWithQualityHeaderValue("application/json"));
////});

////var app = builder.Build();

////app.UseForwardedHeaders(new ForwardedHeadersOptions
////{
////    ForwardedHeaders = ForwardedHeaders.XForwardedFor | ForwardedHeaders.XForwardedProto
////});

////app.UsePathBase("/erp");

////app.UseHttpsRedirection();
////app.UseStaticFiles();
////app.UseRouting();

////app.UseSession();

////app.UseAuthentication();
////app.UseAuthorization();

////app.MapControllerRoute(
////    name: "default",
////    pattern: "{controller=Account}/{action=Login}/{id?}");

////app.Run();







//using Microsoft.AspNetCore.Authentication.Cookies;
//using Microsoft.AspNetCore.Authorization;
//using Microsoft.AspNetCore.Mvc.Authorization;
//using Microsoft.AspNetCore.HttpOverrides;
//using Microsoft.AspNetCore.DataProtection;

//var builder = WebApplication.CreateBuilder(args);

//// 🔐 Persist Data Protection keys (CRITICAL)
//builder.Services.AddDataProtection()
//    .PersistKeysToFileSystem(new DirectoryInfo("/var/www/erp/keys"))
//    .SetApplicationName("BillingERP");

//// Enforce auth globally
//builder.Services.AddControllersWithViews(options =>
//{
//    var policy = new AuthorizationPolicyBuilder()
//        .RequireAuthenticatedUser()
//        .Build();
//    options.Filters.Add(new AuthorizeFilter(policy));
//});

//// Cookie authentication (ROOT BASED)
//builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
//    .AddCookie(options =>
//    {
//        options.LoginPath = "/Account/Login";
//        options.LogoutPath = "/Account/Logout";
//        options.AccessDeniedPath = "/Account/AccessDenied";

//        options.Cookie.Path = "/";
//        options.ExpireTimeSpan = TimeSpan.FromMinutes(60);
//        options.SlidingExpiration = true;
//    });

//// Session
//builder.Services.AddSession(options =>
//{
//    options.IdleTimeout = TimeSpan.FromHours(8);
//    options.Cookie.HttpOnly = true;
//    options.Cookie.IsEssential = true;
//    options.Cookie.Path = "/";
//});

//// HttpClient
//builder.Services.AddHttpClient("ApiClient", client =>
//{
//    var baseUrl = builder.Configuration["ApiBaseUrl"]
//                  ?? "https://localhost:7293/";

//    client.BaseAddress = new Uri(baseUrl);
//    client.DefaultRequestHeaders.Accept.Add(
//        new System.Net.Http.Headers.MediaTypeWithQualityHeaderValue("application/json"));
//});

//var app = builder.Build();

//// Required behind Nginx
//app.UseForwardedHeaders(new ForwardedHeadersOptions
//{
//    ForwardedHeaders = ForwardedHeaders.XForwardedFor | ForwardedHeaders.XForwardedProto
//});

//// Let Nginx handle HTTPS
//if (!app.Environment.IsProduction())
//{
//    app.UseHttpsRedirection();
//}

//app.UseStaticFiles();
//app.UseRouting();

//app.UseSession();
//app.UseAuthentication();
//app.UseAuthorization();

//app.MapControllerRoute(
//    name: "default",
//    pattern: "{controller=Account}/{action=Login}/{id?}");

//app.Run();



//var builder = WebApplication.CreateBuilder(args);

//builder.Services.AddControllersWithViews();

//// Cookie authentication
//builder.Services.AddAuthentication("Cookies")
//    .AddCookie("Cookies", options =>
//    {
//        options.LoginPath = "/Account/Login";
//        options.LogoutPath = "/Account/Logout";
//        options.AccessDeniedPath = "/Account/AccessDenied";
//        options.ExpireTimeSpan = TimeSpan.FromHours(8);
//        options.SlidingExpiration = true;
//    });

//// HttpClient for API calls
//builder.Services.AddHttpClient("ApiClient", client =>
//{
//    client.BaseAddress = new Uri(builder.Configuration["ApiBaseUrl"]);
//    client.DefaultRequestHeaders.Accept.Add(
//        new System.Net.Http.Headers.MediaTypeWithQualityHeaderValue("application/json"));
//});

//var app = builder.Build();

//app.UseHttpsRedirection();
//app.UseStaticFiles();
//app.UseRouting();

//app.UseAuthentication();
//app.UseAuthorization();


//app.MapControllerRoute(
//    name: "default",
//    pattern: "{controller=Account}/{action=Login}/{id?}");
//app.Run();


//using Microsoft.AspNetCore.Authentication.Cookies;
//using Microsoft.AspNetCore.Authorization;
//using Microsoft.AspNetCore.Mvc.Authorization;

//var builder = WebApplication.CreateBuilder(args);

//builder.Services.AddControllersWithViews(options =>
//{
//    var policy = new AuthorizationPolicyBuilder()
//        .RequireAuthenticatedUser()
//        .Build();
//    options.Filters.Add(new AuthorizeFilter(policy)); // All pages require login by default
//});

//builder.Services.AddAuthentication("Cookies")
//    .AddCookie("Cookies", options =>
//    {
//        options.LoginPath = "/Account/Login";
//        options.LogoutPath = "/Account/Logout";
//        options.ExpireTimeSpan = TimeSpan.FromHours(8);
//        options.SlidingExpiration = true;
//    });

//builder.Services.AddHttpClient("ApiClient", client =>
//{
//    client.BaseAddress = new Uri(builder.Configuration["ApiBaseUrl"]);
//    client.DefaultRequestHeaders.Accept.Add(new System.Net.Http.Headers.MediaTypeWithQualityHeaderValue("application/json"));
//});

//var app = builder.Build();

//app.UseHttpsRedirection();
//app.UseStaticFiles();
//app.UseRouting();

//app.UseAuthentication();
//app.UseAuthorization();

//app.MapControllerRoute(
//    name: "default",
//    pattern: "{controller=Account}/{action=Login}/{id?}");

//app.Run();







//using Microsoft.AspNetCore.Authentication.Cookies;
//using Microsoft.AspNetCore.Authorization;
//using Microsoft.AspNetCore.Mvc.Authorization;
//using Microsoft.AspNetCore.HttpOverrides;
//using Microsoft.AspNetCore.DataProtection;

//var builder = WebApplication.CreateBuilder(args);

//// 🔐 Persist Data Protection keys (CRITICAL)
//builder.Services.AddDataProtection()
//    .PersistKeysToFileSystem(new DirectoryInfo("/var/www/erp/keys"))
//    .SetApplicationName("BillingERP");

//// Enforce auth globally
//builder.Services.AddControllersWithViews(options =>
//{
//    var policy = new AuthorizationPolicyBuilder()
//        .RequireAuthenticatedUser()
//        .Build();
//    options.Filters.Add(new AuthorizeFilter(policy));
//});

//// Cookie authentication (ROOT BASED)
//builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
//    .AddCookie(options =>
//    {
//        options.LoginPath = "/Account/Login";
//        options.LogoutPath = "/Account/Logout";
//        options.AccessDeniedPath = "/Account/AccessDenied";

//        options.Cookie.Path = "/";
//        options.ExpireTimeSpan = TimeSpan.FromMinutes(60);
//        options.SlidingExpiration = true;
//    });

//// Session
//builder.Services.AddSession(options =>
//{
//    options.IdleTimeout = TimeSpan.FromHours(8);
//    options.Cookie.HttpOnly = true;
//    options.Cookie.IsEssential = true;
//    options.Cookie.Path = "/";
//});

//// HttpClient
//builder.Services.AddHttpClient("ApiClient", client =>
//{
//    var baseUrl = builder.Configuration["ApiBaseUrl"]
//                  ?? "https://localhost:7293/";

//    client.BaseAddress = new Uri(baseUrl);
//    client.DefaultRequestHeaders.Accept.Add(
//        new System.Net.Http.Headers.MediaTypeWithQualityHeaderValue("application/json"));
//});

//var app = builder.Build();

//// Required behind Nginx
//app.UseForwardedHeaders(new ForwardedHeadersOptions
//{
//    ForwardedHeaders = ForwardedHeaders.XForwardedFor | ForwardedHeaders.XForwardedProto
//});

//// Let Nginx handle HTTPS
//if (!app.Environment.IsProduction())
//{
//    app.UseHttpsRedirection();
//}

//app.UseStaticFiles();
//app.UseRouting();

//app.UseSession();
//app.UseAuthentication();
//app.UseAuthorization();

//app.MapControllerRoute(
//    name: "default",
//    pattern: "{controller=Account}/{action=Login}/{id?}");

//app.Run();



using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.Authorization;
using System.Text.Json.Serialization;

using Microsoft.AspNetCore.HttpOverrides;
using Microsoft.AspNetCore.DataProtection;
using System.Net.Http.Headers;

var builder = WebApplication.CreateBuilder(args);

// ======================= DATA PROTECTION =======================
builder.Services.AddDataProtection()
    .PersistKeysToFileSystem(new DirectoryInfo("/var/www/erp/keys"))
    .SetApplicationName("BillingERP");

// ======================= MVC + GLOBAL AUTH =======================
builder.Services.AddControllersWithViews(options =>
{
    var policy = new AuthorizationPolicyBuilder()
        .RequireAuthenticatedUser()
        .Build();

    options.Filters.Add(new AuthorizeFilter(policy));
})
.AddJsonOptions(options =>
{
    options.JsonSerializerOptions.PropertyNameCaseInsensitive = true;
    options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter());
});

// ======================= COOKIE AUTH =======================
builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.LoginPath = "/Account/Login";
        options.LogoutPath = "/Account/Logout";

        options.ExpireTimeSpan = TimeSpan.FromMinutes(60);
        options.SlidingExpiration = true;
    });

// ======================= SESSION =======================
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromHours(8);
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
});

// ======================= HTTP CLIENT =======================
builder.Services.AddHttpClient("ApiClient", client =>
{
    var baseUrl = builder.Configuration["ApiBaseUrl"]
                  ?? "https://localhost:7293/";

    client.BaseAddress = new Uri(baseUrl);
    client.DefaultRequestHeaders.Accept.Add(
        new MediaTypeWithQualityHeaderValue("application/json"));
});

var app = builder.Build();

// ======================= REVERSE PROXY =======================
app.UseForwardedHeaders(new ForwardedHeadersOptions
{
    ForwardedHeaders =
        ForwardedHeaders.XForwardedFor |
        ForwardedHeaders.XForwardedProto
});

// ======================= MIDDLEWARE =======================
if (!app.Environment.IsProduction())
{
    app.UseHttpsRedirection();
}

app.UseStaticFiles();
app.UseRouting();

app.UseSession();

app.UseAuthentication();
app.UseAuthorization();

// ======================= ROUTES =======================
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Account}/{action=Login}/{id?}");

app.Run();