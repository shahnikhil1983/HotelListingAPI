using AutoMapper;
using HotelListingAPI.Data;
using HotelListingAPI.DTOs.Country;
using HotelListingAPI.DTOs.Hotel;
using static HotelListingAPI.MappingProfiles.CountryMappingProfile;

namespace HotelListingAPI.MappingProfiles;

public class HotelMappingProfile : Profile
{
	public HotelMappingProfile()
	{
		//CreateMap<Source, Destination>();
		CreateMap<Hotel, GetHotelDto>()
			 .ForMember(d => d.Country, cfg => cfg.MapFrom<CountryNameResolver>());
		CreateMap<CreateHotelDto, Hotel>();
	}								  
}
public class CountryMappingProfile : Profile
{
	public CountryMappingProfile()
	{
		
		CreateMap<Country, GetCountryDto>();
		CreateMap<Country, GetCountriesDto>();
		CreateMap<CreateHotelDto, Hotel>();
	}

	public class CountryNameResolver : IValueResolver<Hotel, GetHotelDto, string>
	{
		public string Resolve(Hotel source, GetHotelDto destination, string destMember, ResolutionContext context)
		{
			return source.Country?.Name ?? string.Empty;
		}
	}

}
