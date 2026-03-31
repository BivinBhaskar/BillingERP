////using BillingERP.API.Hubs; // ? Add this (for SignalR Hub)
////using BillingERP.BL.Services;
////using BillingERP.BL.Services.Interfaces;
////using BillingERP.DL.Data;
////using BillingERP.Lib.MappingProfiles;
////using Microsoft.AspNetCore.Authentication.JwtBearer;
////using Microsoft.EntityFrameworkCore;
////using Microsoft.IdentityModel.Tokens;
////using System.Text;
////using System.Text.Json.Serialization;

////var builder = WebApplication.CreateBuilder(args);

////builder.Services.AddControllers()
////    .AddJsonOptions(options =>
////    {
////        // ? Prevent object cycle serialization errors
////        options.JsonSerializerOptions.ReferenceHandler = ReferenceHandler.IgnoreCycles;
////        options.JsonSerializerOptions.WriteIndented = true;
////    });

////builder.Services.AddEndpointsApiExplorer();
////builder.Services.AddSwaggerGen();

////// ? Database connection
////builder.Services.AddDbContext<BillingContext>(options =>
////    options.UseSqlServer(builder.Configuration.GetConnectionString("BillingDb")));

////// ? Register application services
////builder.Services.AddScoped<IUserService, UserService>();
////builder.Services.AddScoped<ICustomerService, CustomerService>();
////builder.Services.AddScoped<IProductService, ProductService>();
////builder.Services.AddScoped<IAccountService, AccountService>();
////builder.Services.AddScoped<IVendorService, VendorService>();
////builder.Services.AddScoped<IExpenseService, ExpenseService>();
////builder.Services.AddScoped<IOrderService, OrderService>();
////builder.Services.AddScoped<IPaymentService, PaymentService>();
////builder.Services.AddScoped<IReportService, ReportService>();
////builder.Services.AddScoped<IProductConversionService, ProductConversionService>();
////// ? Register SignalR
////builder.Services.AddSignalR();

////// ? Automapper profiles
////builder.Services.AddAutoMapper(
////    typeof(AccountProfile).Assembly,
////    typeof(ProductProfile).Assembly,
////    typeof(CustomerProfile).Assembly,
////    typeof(VendorProfile).Assembly,
////    typeof(ExpenseProfile).Assembly,
////    typeof(OrderProfile).Assembly
////);

////// ? JWT Authentication setup
////var jwtSection = builder.Configuration.GetSection("Jwt");
////var key = Encoding.UTF8.GetBytes(jwtSection["Key"]);

////builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
////    .AddJwtBearer(options =>
////    {
////        options.TokenValidationParameters = new TokenValidationParameters
////        {
////            ValidateIssuer = true,
////            ValidIssuer = jwtSection["Issuer"],
////            ValidateAudience = true,
////            ValidAudience = jwtSection["Audience"],
////            ValidateIssuerSigningKey = true,
////            IssuerSigningKey = new SymmetricSecurityKey(key),
////            ValidateLifetime = true
////        };
////    });

////// ? CORS (allow MVC + SignalR)
////builder.Services.AddCors(options =>
////{
////    options.AddPolicy("AllowMvcApp", policy =>
////    {
////        policy.WithOrigins("https://localhost:7125") // your MVC app
////              .AllowAnyHeader()
////              .AllowAnyMethod()
////              .AllowCredentials(); // ? Needed for SignalR
////    });
////});

////var app = builder.Build();

////// ? Ensure admin exists on first run
////using (var scope = app.Services.CreateScope())
////{
////    var context = scope.ServiceProvider.GetRequiredService<BillingContext>();
////    var userService = scope.ServiceProvider.GetRequiredService<IUserService>();

////    //Intially admin user creation
////    //using (var scope = app.Services.CreateScope())
////    //{
////    //    var context = scope.ServiceProvider.GetRequiredService<BillingContext>();
////    //    var userService = scope.ServiceProvider.GetRequiredService<IUserService>();

////    //    context.Database.EnsureCreated();

////    //    if (!context.User.Any())
////    //    {
////    //        var admin = new BillingERP.Lib.Models.User
////    //        {
////    //            UserName = "admin",
////    //            Email = "admin@local",
////    //            IsAdmin = true,
////    //            IsActive = true
////    //        };
////    //        await userService.CreateAsync(admin, "admin123");
////    //    }
////    //}

////    // ? Swagger (for testing APIs)
////    if (app.Environment.IsDevelopment())
////    {
////        app.UseSwagger();
////        app.UseSwaggerUI();
////    }

////    // ? Middleware
////    app.UseHttpsRedirection();
////    app.UseCors("AllowMvcApp");
////    app.UseAuthentication();
////    app.UseAuthorization();

////    app.MapControllers();

////    // ? SignalR Hub mapping (for live dashboard updates)
////    app.MapHub<NotificationsHub>("/hubs/notifications");

////    app.Run();
////}
//using BillingERP.API.Hubs;
//using BillingERP.BL.Services;
//using BillingERP.BL.Services.Interfaces;
//using BillingERP.DL.Data;
//using BillingERP.Lib.MappingProfiles;
//using Microsoft.AspNetCore.Authentication.JwtBearer;
//using Microsoft.EntityFrameworkCore;
//using Microsoft.IdentityModel.Tokens;
//using System.Text;
//using System.Text.Json.Serialization;

//var builder = WebApplication.CreateBuilder(args);

//// ======================= URL BINDING =======================
//if (!builder.Environment.IsDevelopment())
//{
//    builder.WebHost.UseUrls("http://0.0.0.0:7293");
//}

//// ======================= CONTROLLERS =======================
//builder.Services.AddControllers()
//    .AddJsonOptions(options =>
//    {
//        options.JsonSerializerOptions.ReferenceHandler = ReferenceHandler.IgnoreCycles;
//        options.JsonSerializerOptions.WriteIndented = true;
//    });

//builder.Services.AddEndpointsApiExplorer();
//builder.Services.AddSwaggerGen();

//// ======================= DATABASE =======================
//builder.Services.AddDbContext<BillingContext>(options =>
//    options.UseSqlServer(builder.Configuration.GetConnectionString("BillingDb")));

//// ======================= SERVICES =======================
//builder.Services.AddScoped<IUserService, UserService>();
//builder.Services.AddScoped<ICustomerService, CustomerService>();
//builder.Services.AddScoped<IProductService, ProductService>();
//builder.Services.AddScoped<IAccountService, AccountService>();
//builder.Services.AddScoped<IVendorService, VendorService>();
//builder.Services.AddScoped<IExpenseService, ExpenseService>();
//builder.Services.AddScoped<IOrderService, OrderService>();
//builder.Services.AddScoped<IPaymentService, PaymentService>();
//builder.Services.AddScoped<IProductConversionService, ProductConversionService>();
//builder.Services.AddScoped<IAccountingReportService, AccountingReportService>();
//builder.Services.AddScoped<IAccountingPostingService, AccountingPostingService>();

//// ======================= SIGNALR =======================
//builder.Services.AddSignalR();

//// ======================= AUTOMAPPER =======================
//builder.Services.AddAutoMapper(
//    typeof(AccountProfile).Assembly,
//    typeof(ProductProfile).Assembly,
//    typeof(CustomerProfile).Assembly,
//    typeof(VendorProfile).Assembly,
//    typeof(ExpenseProfile).Assembly,
//    typeof(OrderProfile).Assembly
//);

//// ======================= JWT AUTH =======================
//var jwtSection = builder.Configuration.GetSection("Jwt");
//var jwtKey = jwtSection["Key"];

//if (string.IsNullOrWhiteSpace(jwtKey))
//{
//    throw new Exception("JWT Key is missing.");
//}

//var key = Encoding.UTF8.GetBytes(jwtKey);

//builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
//    .AddJwtBearer(options =>
//    {
//        options.TokenValidationParameters = new TokenValidationParameters
//        {
//            ValidateIssuer = true,
//            ValidIssuer = jwtSection["Issuer"],
//            ValidateAudience = true,
//            ValidAudience = jwtSection["Audience"],
//            ValidateIssuerSigningKey = true,
//            IssuerSigningKey = new SymmetricSecurityKey(key),
//            ValidateLifetime = true
//        };
//    });

//// ? CORS (allow MVC + SignalR)
//builder.Services.AddCors(options =>
//{
//    options.AddPolicy("AllowMvcApp", policy =>
//    {
//        policy.WithOrigins(
//                "http://bsw-erp.codeedextechnologies.com",
//                "https://bsw-erp.codeedextechnologies.com",
//                "https://localhost:7125"
//            )
//            .AllowAnyHeader()
//            .AllowAnyMethod()
//            .AllowCredentials();
//    });
//});

//var app = builder.Build();

//// ======================= APPLY MIGRATIONS =======================
//using (var scope = app.Services.CreateScope())
//{
//    var db = scope.ServiceProvider.GetRequiredService<BillingContext>();

//    try
//    {
//        db.Database.Migrate();
//    }
//    catch (Exception ex)
//    {
//        Console.WriteLine("Database migration failed:");
//        Console.WriteLine(ex.Message);
//        throw;
//    }
//}
//// ======================= SEED DATA =======================
//using (var scope = app.Services.CreateScope())
//{
//    var context = scope.ServiceProvider.GetRequiredService<BillingContext>();
//    var userService = scope.ServiceProvider.GetRequiredService<IUserService>();

//    if (!context.User.Any())
//    {
//        var admin = new BillingERP.Lib.Models.User
//        {
//            UserName = "admin",
//            Email = "admin@local",
//            IsAdmin = true,
//            IsActive = true
//        };

//        await userService.CreateAsync(admin, "admin123");
//    }
//}

//// ======================= MIDDLEWARE =======================
//if (app.Environment.IsDevelopment())
//{
//    app.UseSwagger();
//    app.UseSwaggerUI();
//    app.UseHttpsRedirection();
//}

//app.UseCors("AllowMvcApp");

//app.UseAuthentication();
//app.UseAuthorization();

//app.MapControllers();
//app.MapHub<NotificationsHub>("/hubs/notifications");

//app.Run();




//using BillingERP.BL.Services;
//using BillingERP.DL.Data;
//using BillingERP.Lib.Models;
//using Microsoft.AspNetCore.Authentication.JwtBearer;
//using Microsoft.EntityFrameworkCore;
//using Microsoft.IdentityModel.Tokens;
//using System.Text;

//var builder = WebApplication.CreateBuilder(args);

//builder.Services.AddControllers();
//builder.Services.AddEndpointsApiExplorer();
//builder.Services.AddSwaggerGen();

//// DbContext
//builder.Services.AddDbContext<BillingContext>(options =>
//    options.UseSqlServer(builder.Configuration.GetConnectionString("BillingDb")));

//// BLL
//builder.Services.AddScoped<IUserService, UserService>();

//// JWT Auth
//var jwtSection = builder.Configuration.GetSection("Jwt");
//var key = Encoding.UTF8.GetBytes(jwtSection["Key"]);

//builder.Services.AddAuthentication(options =>
//{
//    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
//    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
//})
//.AddJwtBearer(options =>
//{
//    options.TokenValidationParameters = new TokenValidationParameters
//    {
//        ValidateIssuer = true,
//        ValidIssuer = jwtSection["Issuer"],
//        ValidateAudience = true,
//        ValidAudience = jwtSection["Audience"],
//        ValidateIssuerSigningKey = true,
//        IssuerSigningKey = new SymmetricSecurityKey(key),
//        ValidateLifetime = true
//    };
//});

//// Enable CORS for MVC client
//builder.Services.AddCors(options =>
//{
//    options.AddPolicy("AllowMvcApp", policy =>
//    {
//        policy.WithOrigins("https://localhost:7125")
//              .AllowAnyHeader()
//              .AllowAnyMethod();
//    });
//});

//var app = builder.Build();

//// Seed admin user
//using (var scope = app.Services.CreateScope())
//{
//    var svc = scope.ServiceProvider;
//    var context = svc.GetRequiredService<BillingContext>();
//    var userService = svc.GetRequiredService<IUserService>();
//    context.Database.EnsureCreated();

//    if (!context.User.Any())
//    {
//        var admin = new BillingERP.Lib.Models.User
//        {
//            UserName = "admin",
//            Email = "admin@local",
//            IsAdmin = true,
//            IsActive = true
//        };
//        userService.CreateAsync(admin, "admin123").GetAwaiter().GetResult();
//        Console.WriteLine("Default admin user created: admin / admin123");
//    }

//}

//if (app.Environment.IsDevelopment())
//{
//    app.UseSwagger();
//    app.UseSwaggerUI();
//}

//app.UseHttpsRedirection();
//app.UseCors("AllowMvcApp");
//app.UseAuthentication();
//app.UseAuthorization();
//app.MapControllers();
//app.Run();




//using BillingERP.BL.Services;
//using BillingERP.BL.Services.Interfaces;
//using BillingERP.DL.Data;
//using BillingERP.Lib.MappingProfiles;
//using Microsoft.AspNetCore.Authentication.JwtBearer;
//using Microsoft.EntityFrameworkCore;
//using Microsoft.IdentityModel.Tokens;
//using System.Text;

//var builder = WebApplication.CreateBuilder(args);

//builder.Services.AddControllers();
//builder.Services.AddEndpointsApiExplorer();
//builder.Services.AddSwaggerGen();

//builder.Services.AddDbContext<BillingContext>(options =>
//    options.UseSqlServer(builder.Configuration.GetConnectionString("BillingDb")));

//// ======================= SERVICES =======================
//builder.Services.AddScoped<IUserService, UserService>();
//builder.Services.AddScoped<ICustomerService, CustomerService>();
//builder.Services.AddScoped<IProductService, ProductService>();
//builder.Services.AddScoped<IAccountService, AccountService>();
//builder.Services.AddScoped<IVendorService, VendorService>();
//builder.Services.AddScoped<IExpenseService, ExpenseService>();
//builder.Services.AddScoped<IOrderService, OrderService>();
//builder.Services.AddScoped<IPaymentService, PaymentService>();
//builder.Services.AddScoped<IProductConversionService, ProductConversionService>();
//builder.Services.AddScoped<IAccountingReportService, AccountingReportService>();
//builder.Services.AddScoped<IAccountingPostingService, AccountingPostingService>();

//// ======================= SIGNALR =======================
//builder.Services.AddSignalR();

//// ======================= AUTOMAPPER =======================
//builder.Services.AddAutoMapper(
//    typeof(AccountProfile).Assembly,
//    typeof(ProductProfile).Assembly,
//    typeof(CustomerProfile).Assembly,
//    typeof(VendorProfile).Assembly,
//    typeof(ExpenseProfile).Assembly,
//    typeof(OrderProfile).Assembly
//);

//var jwtSection = builder.Configuration.GetSection("Jwt");
//var key = Encoding.UTF8.GetBytes(jwtSection["Key"]);

//builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
//    .AddJwtBearer(options =>
//    {
//        options.TokenValidationParameters = new TokenValidationParameters
//        {
//            ValidateIssuer = true,
//            ValidIssuer = jwtSection["Issuer"],
//            ValidateAudience = true,
//            ValidAudience = jwtSection["Audience"],
//            ValidateIssuerSigningKey = true,
//            IssuerSigningKey = new SymmetricSecurityKey(key),
//            ValidateLifetime = true
//        };
//    });

//builder.Services.AddCors(options =>
//{
//    options.AddPolicy("AllowMvcApp", policy =>
//    {
//        policy.WithOrigins("https://localhost:7125")
//              .AllowAnyHeader()
//              .AllowAnyMethod();
//    });
//});

//var app = builder.Build();

//using (var scope = app.Services.CreateScope())
//{
//    var context = scope.ServiceProvider.GetRequiredService<BillingContext>();
//    var userService = scope.ServiceProvider.GetRequiredService<IUserService>();

//    context.Database.EnsureCreated();


//    if (!context.User.Any())
//    {
//        var admin = new BillingERP.Lib.Models.User
//        {
//            UserName = "admin",
//            Email = "admin@local",
//            IsAdmin = true,
//            IsActive = true
//        };
//        await userService.CreateAsync(admin, "admin123");
//    }
//}




//using BillingERP.API.Hubs;
//using BillingERP.BL.Services;
//using BillingERP.BL.Services.Interfaces;
//using BillingERP.DL.Data;
//using BillingERP.Lib.MappingProfiles;
//using Microsoft.AspNetCore.Authentication.JwtBearer;
//using Microsoft.EntityFrameworkCore;
//using Microsoft.IdentityModel.Tokens;
//using System.Text;
//using System.Text.Json.Serialization;

//var builder = WebApplication.CreateBuilder(args);

//// ======================= URL BINDING =======================
//if (!builder.Environment.IsDevelopment())
//{
//    builder.WebHost.UseUrls("http://0.0.0.0:7293");
//}

//// ======================= CONTROLLERS =======================
//builder.Services.AddControllers()
//    .AddJsonOptions(options =>
//    {
//        options.JsonSerializerOptions.ReferenceHandler = ReferenceHandler.IgnoreCycles;
//        options.JsonSerializerOptions.WriteIndented = true;
//    });

//builder.Services.AddEndpointsApiExplorer();
//builder.Services.AddSwaggerGen();

//// ======================= DATABASE =======================
//builder.Services.AddDbContext<BillingContext>(options =>
//    options.UseSqlServer(builder.Configuration.GetConnectionString("BillingDb")));

//// ======================= SERVICES =======================
//builder.Services.AddScoped<IUserService, UserService>();
//builder.Services.AddScoped<ICustomerService, CustomerService>();
//builder.Services.AddScoped<IProductService, ProductService>();
//builder.Services.AddScoped<IAccountService, AccountService>();
//builder.Services.AddScoped<IVendorService, VendorService>();
//builder.Services.AddScoped<IExpenseService, ExpenseService>();
//builder.Services.AddScoped<IOrderService, OrderService>();
//builder.Services.AddScoped<IPaymentService, PaymentService>();
//builder.Services.AddScoped<IProductConversionService, ProductConversionService>();
//builder.Services.AddScoped<IAccountingReportService, AccountingReportService>();
//builder.Services.AddScoped<IAccountingPostingService, AccountingPostingService>();

//// ======================= SIGNALR =======================
//builder.Services.AddSignalR();

//// ======================= AUTOMAPPER =======================
//builder.Services.AddAutoMapper(
//    typeof(AccountProfile).Assembly,
//    typeof(ProductProfile).Assembly,
//    typeof(CustomerProfile).Assembly,
//    typeof(VendorProfile).Assembly,
//    typeof(ExpenseProfile).Assembly,
//    typeof(OrderProfile).Assembly
//);

//// ======================= JWT AUTH =======================
//var jwtSection = builder.Configuration.GetSection("Jwt");
//var jwtKey = jwtSection["Key"];

//if (string.IsNullOrWhiteSpace(jwtKey))
//{
//    throw new Exception("JWT Key is missing.");
//}

//var key = Encoding.UTF8.GetBytes(jwtKey);

//builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
//    .AddJwtBearer(options =>
//    {
//        options.TokenValidationParameters = new TokenValidationParameters
//        {
//            ValidateIssuer = true,
//            ValidIssuer = jwtSection["Issuer"],
//            ValidateAudience = true,
//            ValidAudience = jwtSection["Audience"],
//            ValidateIssuerSigningKey = true,
//            IssuerSigningKey = new SymmetricSecurityKey(key),
//            ValidateLifetime = true
//        };
//    });

//// ======================= CORS =======================
//builder.Services.AddCors(options =>
//{
//    options.AddPolicy("AllowMvcApp", policy =>
//    {
//        policy.WithOrigins(
//                "http://bsw-erp.codeedextechnologies.com",
//                "https://bsw-erp.codeedextechnologies.com",
//                "https://localhost:7125"
//            )
//            .AllowAnyHeader()
//            .AllowAnyMethod()
//            .AllowCredentials();
//    });
//});

//var app = builder.Build();

//// ======================= APPLY MIGRATIONS =======================
//using (var scope = app.Services.CreateScope())
//{
//    var db = scope.ServiceProvider.GetRequiredService<BillingContext>();

//    try
//    {
//        db.Database.Migrate();
//    }
//    catch (Exception ex)
//    {
//        Console.WriteLine("Database migration failed:");
//        Console.WriteLine(ex.Message);
//        throw;
//    }
//}
//// ======================= SEED DATA =======================
//using (var scope = app.Services.CreateScope())
//{
//    var context = scope.ServiceProvider.GetRequiredService<BillingContext>();
//    var userService = scope.ServiceProvider.GetRequiredService<IUserService>();

//    if (!context.User.Any())
//    {
//        var admin = new BillingERP.Lib.Models.User
//        {
//            UserName = "admin",
//            Email = "admin@local",
//            IsAdmin = true,
//            IsActive = true
//        };

//        await userService.CreateAsync(admin, "admin123");
//    }
//}

//// ======================= MIDDLEWARE =======================
//if (app.Environment.IsDevelopment())
//{
//    app.UseSwagger();
//    app.UseSwaggerUI();
//    app.UseHttpsRedirection();
//}

//app.UseCors("AllowMvcApp");

//app.UseAuthentication();
//app.UseAuthorization();

//app.MapControllers();
//app.MapHub<NotificationsHub>("/hubs/notifications");

//app.Run();

//using BillingERP.API.Hubs;
//using BillingERP.BL.Services;
//using BillingERP.BL.Services.Interfaces;
//using BillingERP.DL.Data;
//using BillingERP.Lib.MappingProfiles;
//using Microsoft.AspNetCore.Authentication.JwtBearer;
//using Microsoft.EntityFrameworkCore;
//using Microsoft.IdentityModel.Tokens;
//using System.Text;
//using System.Text.Json.Serialization;

//var builder = WebApplication.CreateBuilder(args);

//// ======================= CONTROLLERS =======================
//builder.Services.AddControllers()
//    .AddJsonOptions(options =>
//    {
//        options.JsonSerializerOptions.ReferenceHandler = ReferenceHandler.IgnoreCycles;
//        options.JsonSerializerOptions.WriteIndented = true;
//    });

//builder.Services.AddEndpointsApiExplorer();
//builder.Services.AddSwaggerGen();

//// ======================= DATABASE =======================
//builder.Services.AddDbContext<BillingContext>(options =>
//    options.UseSqlServer(
//        builder.Configuration.GetConnectionString("BillingDb"),
//        sql => sql.EnableRetryOnFailure()
//    )
//);

//// ======================= SERVICES =======================
//builder.Services.AddScoped<IUserService, UserService>();
//builder.Services.AddScoped<ICustomerService, CustomerService>();
//builder.Services.AddScoped<IProductService, ProductService>();
//builder.Services.AddScoped<IAccountService, AccountService>();
//builder.Services.AddScoped<IVendorService, VendorService>();
//builder.Services.AddScoped<IExpenseService, ExpenseService>();
//builder.Services.AddScoped<IOrderService, OrderService>();
//builder.Services.AddScoped<IPaymentService, PaymentService>();
//builder.Services.AddScoped<IProductConversionService, ProductConversionService>();

//// Accounting
//builder.Services.AddScoped<IAccountingReportService, AccountingReportService>();
//builder.Services.AddScoped<IAccountingPostingService, AccountingPostingService>();

//// ======================= SIGNALR =======================
//builder.Services.AddSignalR();

//// ======================= AUTOMAPPER =======================
//builder.Services.AddAutoMapper(
//    typeof(AccountProfile).Assembly,
//    typeof(ProductProfile).Assembly,
//    typeof(CustomerProfile).Assembly,
//    typeof(VendorProfile).Assembly,
//    typeof(ExpenseProfile).Assembly,
//    typeof(OrderProfile).Assembly
//);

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
//        policy.WithOrigins("https://localhost:7125")
//              .AllowAnyHeader()
//              .AllowAnyMethod()
//              .AllowCredentials();
//    });
//});

//var app = builder.Build();

//// ======================= MIGRATIONS =======================
//using (var scope = app.Services.CreateScope())
//{
//    var db = scope.ServiceProvider.GetRequiredService<BillingContext>();
//    db.Database.Migrate();
//}

//// ======================= SEED ADMIN =======================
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
//            new BillingERP.Lib.Models.User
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
//if (app.Environment.IsDevelopment())
//{
//    app.UseSwagger();
//    app.UseSwaggerUI();
//    app.UseHttpsRedirection();
//}

//app.UseHttpsRedirection();
//app.UseCors("AllowMvcApp");

//app.UseAuthentication();
//app.UseAuthorization();

//app.MapControllers();
////app.MapHub<BillingERP.API.Hubs.NotificationHub>("/hubs/notifications");

//app.Run();


using BillingERP.API.Hubs;
using BillingERP.Application;
using BillingERP.Application.Interfaces;
using BillingERP.Infrastructure;
using BillingERP.Infrastructure.Persistence;


using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using System.Text;
using System.Text.Json.Serialization;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// ======================= CONTROLLERS =======================
builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.ReferenceHandler = ReferenceHandler.IgnoreCycles;
        options.JsonSerializerOptions.WriteIndented = true;
        options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter());
    });

// ======================= DATABASE =======================
builder.Services.AddDbContext<BillingContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("BillingDb"),
        sql => sql.EnableRetryOnFailure()
    ) 
);
//);

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// ======================= CLEAN ARCHITECTURE DI =======================
builder.Services.AddApplication();
builder.Services.AddInfrastructure(builder.Configuration);

// ======================= SIGNALR =======================
builder.Services.AddSignalR();

// ======================= JWT AUTH =======================
var jwtSection = builder.Configuration.GetSection("Jwt");
var key = Encoding.UTF8.GetBytes(jwtSection["Key"]);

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

// ======================= MIGRATIONS =======================
try
{
    using var scope = app.Services.CreateScope();
    var db = scope.ServiceProvider.GetRequiredService<
        BillingERP.Infrastructure.Persistence.BillingContext>();
    db.Database.Migrate();
}
catch (Exception ex)
{
    Console.WriteLine("DB migration failed: " + ex.Message);
}

// ======================= SWAGGER =======================
app.UseSwagger();
app.UseSwaggerUI();

//// ======================= SEED ADMIN =======================
using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<BillingContext>();
    var userService = scope.ServiceProvider.GetRequiredService<IUserService>();

    // ✅ THIS CREATES TABLES IN AZURE SQL / DOCKER SQL
    context.Database.Migrate();

    // Seed admin user (only once)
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


// ======================= MIDDLEWARE =======================
app.UseHttpsRedirection();

app.UseCors("AllowMvcApp");

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();
// app.MapHub<NotificationHub>("/hubs/notifications");

app.Run();
