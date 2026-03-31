using BillingERP.Domain.Interfaces;
using BillingERP.Infrastructure.Persistence;
using BillingERP.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace BillingERP.Infrastructure
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddInfrastructure(
            this IServiceCollection services,
            IConfiguration configuration)
        {
            services.AddDbContext<BillingContext>(options =>
                options.UseSqlServer(configuration.GetConnectionString("BillingDb")));

            services.AddScoped<ICustomerRepository, CustomerRepository>();
            services.AddScoped<IProductRepository, ProductRepository>();
            services.AddScoped<IVendorRepository, VendorRepository>();
            services.AddScoped<IExpenseRepository, ExpenseRepository>();
            services.AddScoped<IOrderRepository, OrderRepository>();
            services.AddScoped<IUserRepository, UserRepository>();
            services.AddScoped<IProductConversionRepository, ProductConversionRepository>();
            services.AddScoped<IPaymentRepository, PaymentRepository>();
            services.AddScoped<IAccountingReportRepository, AccountingReportRepository>();
            services.AddScoped<IAccountingPostingRepository, AccountingPostingRepository>();
            services.AddScoped<IAccountRepository, AccountRepository>();

            return services;
        }
    }
}