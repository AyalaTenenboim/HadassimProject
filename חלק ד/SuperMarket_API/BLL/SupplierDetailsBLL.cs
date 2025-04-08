using DBEntity.Models;
using DTO;
using IBLL;
using IDAL;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using DAL;

namespace BLL
{
    public class SupplierDetailsBLL : ISupplierDetailsBLL
    {
        private readonly ILogger<SupplierDetailsBLL> _logger;
        private readonly ISupplierDetailsDAL _supplierDetailsDAL;
        AutoMapper.MapperConfiguration configSupplierConverter;

        public SupplierDetailsBLL(ISupplierDetailsDAL supplierDetailsDAL, ILogger<SupplierDetailsBLL> logger)
        {
            _logger = logger;
            _supplierDetailsDAL = supplierDetailsDAL;
            configSupplierConverter = new AutoMapper.MapperConfiguration(a =>
                     a.CreateMap<SupplierDetails, SupplierDetailsDTO>()
                     .ForMember(x => x.SupplierId, s => s.MapFrom(p => p.SupplierId))
                     .ReverseMap()
                     );
        }

        public async Task<SupplierDetailsDTO> GetSupplierDetailsByNameAndPhone(string companyName, string phoneNumber)
        {
            _logger.LogError($"ארעה שגיאה קריטית בפונקציה {nameof(GetSupplierDetailsByNameAndPhone)}");

            var supplier = await _supplierDetailsDAL.GetSupplierDetailsByNameAndPhone(companyName, phoneNumber);

            SupplierDetailsDTO supplierDetail = new SupplierDetailsDTO();
            supplierDetail = convertSupplier(supplier);

            return supplierDetail;
        }

        public async Task<List<SupplierDetailsDTO>> GetAllSupplierDetails()
        {
            _logger.LogError($"ארעה שגיאה קריטית בפונקציה {nameof(GetAllSupplierDetails)}");

            var supplier = await _supplierDetailsDAL.GetAllSupplierDetails();

            List<SupplierDetailsDTO> supplierDetails = new List<SupplierDetailsDTO>();

            supplier.ForEach(c => supplierDetails.Add(convertSupplier(c)));

            return supplierDetails;
        }
        public async Task<SupplierDetailsDTO> AddSupplier(SupplierDetailsDTO supplierDetails)
        {
            _logger.LogError($"ארעה שגיאה קריטית בפונקציה {nameof(AddSupplier)}");

            SupplierDetails supplierDetail = convertSupplier(supplierDetails);

            var supplier = await _supplierDetailsDAL.AddSupplier(supplierDetail);

            SupplierDetailsDTO supplierDetailsDTO = new SupplierDetailsDTO();
            supplierDetailsDTO = convertSupplier(supplier);

            return supplierDetailsDTO;
        }

        private SupplierDetailsDTO convertSupplier(SupplierDetails source)
        {
            AutoMapper.Mapper mapper = new(configSupplierConverter);

            SupplierDetailsDTO supplier = mapper.Map<SupplierDetailsDTO>(source);

            return supplier;

        }

        private SupplierDetails convertSupplier(SupplierDetailsDTO source)
        {
            AutoMapper.Mapper mapper = new(configSupplierConverter);

            SupplierDetails supplier = mapper.Map<SupplierDetails>(source);

            return supplier;

        }
    }
}
