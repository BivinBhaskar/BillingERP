using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using global::BillingERP.Domain.Entities;

namespace BillingERP.Application.Interfaces
{
    public interface IUserService
    {
        Task<User?> AuthenticateAsync(string userName, string password);
        Task<User> CreateAsync(User user, string password);
        Task<User?> GetByUsernameAsync(string userName);
    }
}