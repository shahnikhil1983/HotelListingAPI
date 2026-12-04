using Microsoft.Build.Framework;

namespace HotelListingAPI.Data;

public class Country
{
	public int CountryId { get; set; }
	public  string Name{ get; set; }
	public required string shortName { get; set; }
	public IList<Hotel> Hotels { get; set; } = [];
}