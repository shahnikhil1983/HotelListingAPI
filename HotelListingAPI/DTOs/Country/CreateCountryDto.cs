using System.ComponentModel.DataAnnotations;

namespace HotelListingAPI.DTOs.Country;

public class CreateCountryDto
{
	[Required]
	[MaxLength(50)]
	public string Name { get; set; }
	[Required]
	[MaxLength(3)]
	public  string shortName { get; set; }
	
}
