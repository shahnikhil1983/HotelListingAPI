using System.ComponentModel.DataAnnotations;

namespace HotelListingAPI.DTOs.Country;

public class UpdateCountryDto : CreateCountryDto
{
	[Required]
	public int Id { get; set; }
}
