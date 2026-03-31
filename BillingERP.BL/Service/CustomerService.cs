using AutoMapper;
using BillingERP.DL.Data;
using BillingERP.Lib.Dtos;
using BillingERP.Lib.Models;
using Microsoft.EntityFrameworkCore;

namespace BillingERP.BL.Services
{
    public class CustomerService : ICustomerService
    {
        private readonly BillingContext _context;
        private readonly IMapper _mapper;

        public CustomerService(BillingContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        public async Task<IEnumerable<CustomerDto>> GetAllAsync()
        {
            var customers = await _context.Customer
                .OrderByDescending(p => p.CreatedDate)
                .ToListAsync();
            return _mapper.Map<IEnumerable<CustomerDto>>(customers);
        }

        public async Task<CustomerDto?> GetByIdAsync(int id)
        {
            var customer = await _context.Customer
                .FirstOrDefaultAsync(p => p.CustomerId == id);

            return customer == null ? null : _mapper.Map<CustomerDto>(customer);
        }

        public async Task<CustomerDto> CreateAsync(CustomerDto customerDto)
        {
            var customer = _mapper.Map<Customer>(customerDto);

            customer.CreatedDate = DateTime.UtcNow;

            _context.Customer.Add(customer);
            await _context.SaveChangesAsync();

            return _mapper.Map<CustomerDto>(customer);
        }

        public async Task<CustomerDto?> UpdateAsync(int id, CustomerDto customerDto)
        {
            var customer = await _context.Customer.FindAsync(id);
            if (customer == null) return null;

            _mapper.Map(customerDto, customer);

            await _context.SaveChangesAsync();

            return _mapper.Map<CustomerDto>(customer);
        }

        public async Task<bool> DeleteAsync(int customerId)
        {
            var existing = await _context.Customer.FirstOrDefaultAsync(c => c.CustomerId == customerId);
            if (existing == null) return false;

            _context.Customer.Remove(existing);  
            await _context.SaveChangesAsync();
            return true;
        }
        //public async Task<CustomerDto?> GetByMobileAsync(string mobile)
        //{
        //    var customer = await _context.Customer
        //        .FirstOrDefaultAsync(c => c.Phone == mobile);

        //    return customer == null ? null : _mapper.Map<CustomerDto>(customer);
        //}

        //public async Task<bool> ExistsByMobileAsync(string mobile)
        //{
        //    return await _context.Customer.AnyAsync(c => c.Phone == mobile);
        //}

        //public async Task<CustomerDto> CreateQuickAsync(string phone, string name, string? address)
        //{
        //    var customer = new Customer
        //    {
        //        Phone = phone,
        //        CustomerName = name,
        //        Address = address,
        //        CreatedDate = DateTime.UtcNow
        //    };

        //    _context.Customer.Add(customer);
        //    await _context.SaveChangesAsync();

        //    return _mapper.Map<CustomerDto>(customer);
        //}
    }
}
