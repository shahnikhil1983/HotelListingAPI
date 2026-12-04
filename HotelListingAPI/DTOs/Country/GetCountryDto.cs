using HotelListingAPI.DTOs.Hotel;

namespace HotelListingAPI.DTOs.Country;

public record GetCountryDto(
	int id,
	string Name,
	string shortName,
	List<GetHotelSlimDto> Hotels
	);
