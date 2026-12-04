namespace HotelListingAPI.DTOs.Hotel;

public record GetHotelDto(
	int Id,
	string Name,
	string Address,
	double Rating,
	int countryId,
	string Country
	);

public record GetHotelSlimDto(
	int Id,
	string Name,
	string Address,
	double Rating	
	);




