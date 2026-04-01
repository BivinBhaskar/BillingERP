


//using BillingERP.API.Hubs;
//using BillingERP.Application;
//using BillingERP.Application.Interfaces;
//using BillingERP.Infrastructure;
//using BillingERP.Infrastructure.Persistence;


//using Microsoft.AspNetCore.Authentication.JwtBearer;
//using Microsoft.IdentityModel.Tokens;
//using System.Text;
//using System.Text.Json.Serialization;
//using Microsoft.EntityFrameworkCore;

//var builder = WebApplication.CreateBuilder(args);

//// ======================= CONTROLLERS =======================
//builder.Services.AddControllers()
//    .AddJsonOptions(options =>
//    {
//        options.JsonSerializerOptions.ReferenceHandler = ReferenceHandler.IgnoreCycles;
//        options.JsonSerializerOptions.WriteIndented = true;
//        options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter());
//    });

//// ======================= DATABASE =======================
//builder.Services.AddDbContext<BillingContext>(options =>
//    options.UseSqlServer(
//        builder.Configuration.GetConnectionString("BillingDb"),
//        sql => sql.EnableRetryOnFailure()
//    ) 
//);
////);

//builder.Services.AddEndpointsApiExplorer();
//builder.Services.AddSwaggerGen();

//// ======================= CLEAN ARCHITECTURE DI =======================
//builder.Services.AddApplication();
//builder.Services.AddInfrastructure(builder.Configuration);

//// ======================= SIGNALR =======================
//builder.Services.AddSignalR();

//// ======================= JWT AUTH =======================
//var jwtSection = builder.Configuration.GetSection("Jwt");
//var key = Encoding.UTF8.GetBytes(jwtSection["Key"]);

//builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
//    .AddJwtBearer(options =>
//    {
//        options.RequireHttpsMetadata = false;
//        options.SaveToken = true;

//        options.TokenValidationParameters = new TokenValidationParameters
//        {
//            ValidateIssuer = true,
//            ValidIssuer = jwtSection["Issuer"],

//            ValidateAudience = true,
//            ValidAudience = jwtSection["Audience"],

//            ValidateIssuerSigningKey = true,
//            IssuerSigningKey = new SymmetricSecurityKey(key),

//            ValidateLifetime = true,
//            ClockSkew = TimeSpan.Zero
//        };
//    });

//// ======================= CORS =======================
//builder.Services.AddCors(options =>
//{
//    options.AddPolicy("AllowMvcApp", policy =>
//    {
//        policy.AllowAnyOrigin()
//              .AllowAnyHeader()
//              .AllowAnyMethod();
//    });
//});

//var app = builder.Build();

//// ======================= MIGRATIONS =======================
//try
//{
//    using var scope = app.Services.CreateScope();
//    var db = scope.ServiceProvider.GetRequiredService<
//        BillingERP.Infrastructure.Persistence.BillingContext>();
//    db.Database.Migrate();
//}
//catch (Exception ex)
//{
//    Console.WriteLine("DB migration failed: " + ex.Message);
//}

//// ======================= SWAGGER =======================
//app.UseSwagger();
//app.UseSwaggerUI();

////// ======================= SEED ADMIN =======================
//using (var scope = app.Services.CreateScope())
//{
//    var context = scope.ServiceProvider.GetRequiredService<BillingContext>();
//    var userService = scope.ServiceProvider.GetRequiredService<IUserService>();

//    // ✅ THIS CREATES TABLES IN AZURE SQL / DOCKER SQL
//    context.Database.Migrate();

//    // Seed admin user (only once)
//    if (!context.User.Any())
//    {
//        await userService.CreateAsync(
//            new BillingERP.Domain.Entities.User
//            {
//                UserName = "admin",
//                Email = "admin@local",
//                IsAdmin = true,
//                IsActive = true
//            },
//            "admin123"
//        );
//    }
//}


//// ======================= MIDDLEWARE =======================
//app.UseHttpsRedirection();

//app.UseCors("AllowMvcApp");

//app.UseAuthentication();
//app.UseAuthorization();

//app.MapControllers();
//// app.MapHub<NotificationHub>("/hubs/notifications");

//app.Run();



using BillingERP.Application;
using BillingERP.Application.Interfaces;
using BillingERP.Infrastructure;
using BillingERP.Infrastructure.Persistence;

using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using Microsoft.EntityFrameworkCore;

using System.Text;
using System.Text.Json.Serialization;

var builder = WebApplication.CreateBuilder(args);

// ======================= CONTROLLERS =======================
builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.ReferenceHandler = ReferenceHandler.IgnoreCycles;
        options.JsonSerializerOptions.WriteIndented = true;
        options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter());
    });

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// ======================= DATABASE =======================
builder.Services.AddDbContext<BillingContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("BillingDb"),
        sql => sql.EnableRetryOnFailure()
    ));

// ======================= CLEAN ARCHITECTURE =======================
builder.Services.AddApplication();
builder.Services.AddInfrastructure(builder.Configuration);

// ======================= SIGNALR =======================
builder.Services.AddSignalR();

// ======================= JWT =======================
var jwtSection = builder.Configuration.GetSection("Jwt");
var key = Encoding.UTF8.GetBytes(jwtSection["Key"]!);

builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.RequireHttpsMetadata = false;
        options.SaveToken = true;

        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidIssuer = jwtSection["Issuer"],

            ValidateAudience = true,
            ValidAudience = jwtSection["Audience"],

            ValidateIssuerSigningKey = true,
            IssuerSigningKey = new SymmetricSecurityKey(key),

            ValidateLifetime = true,
            ClockSkew = TimeSpan.Zero
        };
    });

// ======================= CORS =======================
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowMvcApp", policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyHeader()
              .AllowAnyMethod();
    });
});

var app = builder.Build();

// ======================= MIGRATION + SEED =======================
using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<BillingContext>();
    var userService = scope.ServiceProvider.GetRequiredService<IUserService>();

    try
    {
        context.Database.Migrate();

        // seed admin
        if (!context.User.Any())
        {
            await userService.CreateAsync(
                new BillingERP.Domain.Entities.User
                {
                    UserName = "admin",
                    Email = "admin@local",
                    IsAdmin = true,
                    IsActive = true
                },
                "admin123"
            );
        }
    }
    catch (Exception ex)
    {
        Console.WriteLine("Migration/Seed failed: " + ex.Message);
    }
}

// ======================= MIDDLEWARE =======================
app.UseSwagger();
app.UseSwaggerUI();

app.UseHttpsRedirection();

app.UseCors("AllowMvcApp");

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();
// app.MapHub<NotificationHub>("/hubs/notifications");

app.Run();