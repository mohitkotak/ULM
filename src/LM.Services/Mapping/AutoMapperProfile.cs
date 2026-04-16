using AutoMapper;
using LM.Core.DTOs;
using LM.Core.Entities;

namespace LM.Services.Mapping
{
    public class AutoMapperProfile : Profile
    {
        public AutoMapperProfile()
        {
            CreateMap<LicenseDetails, LicenseDto>()
                .ForMember(d => d.Status, o => o.MapFrom(s => s.Status.ToString()))
                .ForMember(d => d.SubscriptionType, o => o.MapFrom(s => s.SubscriptionType.ToString()));

            CreateMap<LicenseDto, LicenseDetails>()
                .ForMember(d => d.Status, o => o.MapFrom(s => Enum.Parse<LicenseStatus>(s.Status)))
                .ForMember(d => d.SubscriptionType, o => o.MapFrom(s => Enum.Parse<SubscriptionType>(s.SubscriptionType)));
        }
    }
}