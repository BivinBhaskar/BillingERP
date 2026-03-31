using AutoMapper;
using BillingERP.Application.DTOs;
using BillingERP.Application.Interfaces;
using BillingERP.Domain.Entities;
using BillingERP.Domain.Interfaces;

namespace BillingERP.Application.Services
{
    public class VendorService : IVendorService
    {
        private readonly IVendorRepository _repository;
        private readonly IMapper _mapper;

        public VendorService(IVendorRepository repository, IMapper mapper)
        {
            _repository = repository;
            _mapper = mapper;
        }

        public async Task<IEnumerable<VendorDto>> GetAllAsync()
        {
            var vendors = await _repository.GetAllAsync();
            return _mapper.Map<IEnumerable<VendorDto>>(vendors);
        }

        public async Task<VendorDto?> GetByIdAsync(long id)
        {
            var vendor = await _repository.GetByIdAsync(id);
            return vendor == null ? null : _mapper.Map<VendorDto>(vendor);
        }

        public async Task<VendorDto> CreateAsync(VendorDto dto)
        {
            var vendor = _mapper.Map<Vendor>(dto);

            vendor.CreatedDate = DateTime.UtcNow;
            vendor.Status = true;

            var created = await _repository.CreateAsync(vendor);

            return _mapper.Map<VendorDto>(created);
        }

        public async Task<VendorDto?> UpdateAsync(long id, VendorDto dto)
        {
            var vendor = _mapper.Map<Vendor>(dto);
            vendor.VendorID = id;

            var updated = await _repository.UpdateAsync(vendor);

            return updated == null ? null : _mapper.Map<VendorDto>(updated);
        }

        public async Task<bool> DeleteAsync(long id)
        {
            return await _repository.DeleteAsync(id);
        }
    }
}