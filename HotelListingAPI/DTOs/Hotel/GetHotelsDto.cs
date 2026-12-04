namespace HotelListingAPI.DTOs.Hotel;
//To Read data from the database and send it to the client,
//we can use a DTO (Data Transfer Object) to define the structure of the data we want to send.
//This allows us to control what data is exposed to the client
//and can help with performance by only sending the necessary data.
public record GetHotelsDto(
	int Id,
	string Name,
	string Address,
	double Rating,
	int CountryId
	);



