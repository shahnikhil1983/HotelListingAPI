using System.ComponentModel.DataAnnotations;

namespace HotelListingAPI.DTOs.Hotel;

public class CreateHotelDto
{
	[Required]		public string Name { get; set; }

	[MaxLength(150)]
	[Required]	
	public string Address { get; set; }
	
	[Range(1,5)]	public double Rating { get; set; }
	
	[Required]	public int CountryId { get; set; }
}



