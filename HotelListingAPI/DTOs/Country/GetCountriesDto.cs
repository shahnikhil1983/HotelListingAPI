namespace HotelListingAPI.DTOs.Country;

public record GetCountriesDto(
	int countryId,
	string Name,
	string shortName
	);
