using BillingERP.Application.Interfaces;
using BillingERP.Application.Services;
using Microsoft.Extensions.DependencyInjection;

namespace BillingERP.Application
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddApplication(this IServiceCollection services)
        {
            services.AddScoped<ICustomerService, CustomerService>();
            services.AddScoped<IProductService, ProductService>();
            services.AddScoped<IVendorService, VendorService>();
            services.AddScoped<IExpenseService, ExpenseService>();
            services.AddScoped<IOrderService, OrderService>();
            services.AddScoped<IUserService, UserService>();
            services.AddScoped<IProductConversionService, ProductConversionService>();
            services.AddScoped<IPaymentService, PaymentService>();
            services.AddScoped<IAccountingReportService, AccountingReportService>();
            services.AddScoped<IAccountingPostingService, AccountingPostingService>();
            services.AddScoped<IAccountService, AccountService>();

            services.AddAutoMapper(typeof(DependencyInjection));

            return services;
        }
    }
}