using DBEntity.Models;
using DTO;
using IBLL;
using IDAL;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLL
{
    public class OwnerSuperMarketBLL : IOwnerSuperMarketBLL
    {
        private readonly ILogger<OwnerSuperMarketBLL> _logger;
        private readonly IOwnerSuperMarketDAL _ownerSuperMarketDAL;
        AutoMapper.MapperConfiguration configOwnerConverter;

        public OwnerSuperMarketBLL(IOwnerSuperMarketDAL ownerSuperMarketDAL, ILogger<OwnerSuperMarketBLL> logger)
        {
            _logger = logger;
            _ownerSuperMarketDAL = ownerSuperMarketDAL;
            configOwnerConverter = new AutoMapper.MapperConfiguration(a =>
                     a.CreateMap<OwnerSuperMarket, OwnerSuperMarketDTO>()
                     .ForMember(x => x.OwnerSuperMarketId, s => s.MapFrom(p => p.OwnerSuperMarketId))
                     .ReverseMap()
                     );
        }

        public async Task<OwnerSuperMarketDTO> GetOwnerSuperMarketByNameAndPhone(string ownerSuperMarketName, string ownerSuperMarketPhone)
        {
            _logger.LogError($"ארעה שגיאה קריטית בפונקציה {nameof(GetOwnerSuperMarketByNameAndPhone)}");

            var owner = await _ownerSuperMarketDAL.GetOwnerSuperMarketByNameAndPhone(ownerSuperMarketName, ownerSuperMarketPhone);

            OwnerSuperMarketDTO ownerSuperMarket = new OwnerSuperMarketDTO();
            ownerSuperMarket = convertOwner(owner);

            return ownerSuperMarket;
        }

        

        private OwnerSuperMarketDTO convertOwner(OwnerSuperMarket source)
        {
            AutoMapper.Mapper mapper = new(configOwnerConverter);

            OwnerSuperMarketDTO owner = mapper.Map<OwnerSuperMarketDTO>(source);

            return owner;

        }

        private OwnerSuperMarket convertOwner(OwnerSuperMarketDTO source)
        {
            AutoMapper.Mapper mapper = new(configOwnerConverter);

            OwnerSuperMarket owner = mapper.Map<OwnerSuperMarket>(source);

            return owner;

        }
    }
}
