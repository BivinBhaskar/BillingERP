using AutoMapper;
using BillingERP.DL.Data;
using BillingERP.Lib.Dtos;
using BillingERP.Lib.Models;
using Microsoft.EntityFrameworkCore;

namespace BillingERP.BL.Services
{
    public class VendorService : IVendorService
    {
        private readonly BillingContext _context;
        private readonly IMapper _mapper;

        public VendorService(BillingContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }
        
    public async Task<IEnumerable<VendorDto>> GetAllAsync()
    {
        var vendors = await _context.Vendor
            .OrderByDescending(p => p.CreatedDate)
            .ToListAsync();
        return _mapper.Map<IEnumerable<VendorDto>>(vendors);
    }

        public async Task<VendorDto?> GetByIdAsync(long id)
        {
            var vendor = await _context.Vendor
                .FirstOrDefaultAsync(p => p.VendorID == id);

            return vendor == null ? null : _mapper.Map<VendorDto>(vendor);
        }

        public async Task<VendorDto> CreateAsync(VendorDto vendorDto)
        {
            var vendor = _mapper.Map<Vendor>(vendorDto);

            vendor.CreatedDate = DateTime.UtcNow;
            vendor.Status = true;

            _context.Vendor.Add(vendor);
            await _context.SaveChangesAsync();

            return _mapper.Map<VendorDto>(vendor);
        }

        public async Task<VendorDto?> UpdateAsync(long id, VendorDto vendorDto)
        {
            var vendor = await _context.Vendor.FindAsync(id);
            if (vendor == null) return null;

            _mapper.Map(vendorDto, vendor);

            await _context.SaveChangesAsync();

            return _mapper.Map<VendorDto>(vendor);
        }

        public async Task<bool> DeleteAsync(long vendorId)
        {
            var vendor = await _context.Vendor.FindAsync(vendorId);
            if (vendor == null) return false;

            _context.Vendor.Remove(vendor);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}
