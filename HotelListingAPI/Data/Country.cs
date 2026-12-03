using Microsoft.Build.Framework;

namespace HotelListingAPI.Data;

public class Country
{
	public int CountryId { get; set; }
	[Required]
	public  string Name{ get; set; }
	[Required]
	public required string shortName { get; set; }
	public IList<Hotel> Hotels { get; set; } = [];
}