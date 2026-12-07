using HotelListingAPI.Constants;
using HotelListingAPI.Contract;
using HotelListingAPI.Data;
using HotelListingAPI.DTOs.Country;
using HotelListingAPI.DTOs.Hotel;
using HotelListingAPI.Results;
using Microsoft.EntityFrameworkCore;

namespace HotelListingAPI.ServiceLayer;
public class CountriesService(HotelListingDbContext context) : ICountriesService
{
	public async Task<Result<IEnumerable<GetCountriesDto>>> GetCountriesAsync()
	{
		var countries = await context.Countries
			.Select(c => new GetCountriesDto(c.CountryId, c.Name, c.ShortName)).ToListAsync();
		//return countries;
		return Result<IEnumerable<GetCountriesDto>>.Success(countries);
	}
	public async Task<Result<GetCountryDto>> GetCountryAsync(int id)
	{
		var country = await context.Countries
						.Where(q => q.CountryId == id)
						.Select(c => new GetCountryDto(c.CountryId, c.Name, c.ShortName,
						c.Hotels.Select(h => new GetHotelSlimDto(h.Id, h.Name, h.Address, h.Rating)).ToList()
						)).FirstOrDefaultAsync();
		return country is null
			? Result<GetCountryDto>.Failure(new Error(ErrorCodes.NotFound, $"Country with id {id} not found"))
			: Result<GetCountryDto>.Success(country);
	}
	public async Task<Result<GetCountryDto>> CreateCountryAsync(CreateCountryDto createDto)
	{
		try
		{
			var exists = await CountryExistsAsync(createDto.Name);
			if (exists)
			{
				return Result<GetCountryDto>.Failure(new Error(ErrorCodes.Conflict, $"Country with name '{createDto.Name}' already exists"));
			}
			var country = new Country
			{
				Name = createDto.Name,
				ShortName = createDto.ShortName
			};

			await context.Countries.AddAsync(country);
			await context.SaveChangesAsync();

			var dto = new GetCountryDto
			(
				country.CountryId,
				country.Name,
				country.ShortName,
				[]
			);
			return Result<GetCountryDto>.Success(dto);
		}
		catch 
		{
			return Result<GetCountryDto>.Failure(new Error(ErrorCodes.Failure, "An unexpected error occurred while creating the country."));
		}
	}
	public async Task<Result> UpdateCountryAsync(int id, UpdateCountryDto updateDto)
	{
		try
		{
			if (id != updateDto.Id)
			{
				return Result.BadRequest(new Error(ErrorCodes.Validation, "Id route vlaue does not match the id in the body"));
			}
			var country = await context.Countries.FindAsync(id);

			if (country is null)
			{
				return Result.NotFound(new Error(ErrorCodes.NotFound, $"Country with id {id} not found"));
			}

			//var duplicateName = await CountryExistsAsync(updateDto.Name);

			//if (duplicateName)
			//{
			//	return Result.Failure(new Error("Conflict", $"Country with name '{updateDto.Name}' already exists"));
			//}
			country.Name = updateDto.Name;
			country.ShortName = updateDto.ShortName;
			context.Countries.Update(country);
			await context.SaveChangesAsync();
			return Result.Success();
		}
		catch (Exception ex)
		{
			return Result.Failure(new Error(ErrorCodes.Failure, "An unexpected error occurred while deleting the country."));
		}
	}

	public async Task<Result> DeleteCountryAsync(int id)
	{
		var country = await context.Countries.FindAsync(id);
		if (country is null)
		{
			return Result.NotFound(new Error("Not Found", $"Country with id {id} not found"));
		}

		context.Countries.Remove(country);
		await context.SaveChangesAsync();
		return Result.Success();

	}
	public async Task<bool> CountryExistsAsync(string name)
	{
		return await context.Countries.AnyAsync(e => e.Name.ToLower().Trim() == name.ToLower().Trim());
	}
	public async Task<bool> CountryExistsAsync(int id)
	{
		return await context.Countries.AnyAsync(e => e.CountryId == id);
	}
}
