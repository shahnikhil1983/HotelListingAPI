using HotelListingAPI.Contract;
using HotelListingAPI.Data;
using HotelListingAPI.DTOs.Country;
using HotelListingAPI.DTOs.Hotel;
using Microsoft.EntityFrameworkCore;
using System.Linq;

namespace HotelListingAPI.ServiceLayer;

public class CountriesService(HotelListingDbContext context) : ICountriesService
{
	public async Task<IEnumerable<GetCountriesDto>> GetCountriesAsync()
	{
		var countries = await context.Countries
			.Select(c => new GetCountriesDto(c.CountryId, c.Name, c.ShortName)).ToListAsync();
		return countries;
	}
	public async Task<GetCountryDto> GetCountryAsync(int id)
	{
		var country = await context.Countries
						.Where(q => q.CountryId == id)
						.Select(c => new GetCountryDto(c.CountryId, c.Name, c.ShortName,
						c.Hotels.Select(h => new GetHotelSlimDto(h.Id, h.Name, h.Address, h.Rating)).ToList()
						)).FirstOrDefaultAsync();
		return country ?? null;
	}
	public async Task<GetCountryDto> CreateCountryAsync(CreateCountryDto createDto)
	{
		var country = new Country
		{
			Name = createDto.Name,
			ShortName = createDto.ShortName
		};
		await context.Countries.AddAsync(country);
		await context.SaveChangesAsync();
		return new GetCountryDto
		(
			country.CountryId,
			country.Name,
			country.ShortName,
			[]
		);

	}
	public async Task UpdateCountryAsync(int id, UpdateCountryDto updateDto)
	{
		var country = await context.Countries.FindAsync(id) ?? throw new Exception("Country not found");
		country.Name = updateDto.Name;
		country.ShortName = updateDto.ShortName;
		context.Countries.Update(country);
		await context.SaveChangesAsync();
	}
	public async Task DeleteCountryAsync(int id)
	{
		var country = await context.Countries.FindAsync(id) ?? throw new Exception("Country not found");

		context.Countries.Remove(country);
		await context.SaveChangesAsync();

	}
	public async Task<bool> CountryExistsAsync(string name)
	{
		return await context.Countries.AnyAsync(e => e.Name == name);
	}
	public async Task<bool> CountryExistsAsync(int id)
	{
		return await context.Countries.AnyAsync(e => e.CountryId == id);
	}
}
