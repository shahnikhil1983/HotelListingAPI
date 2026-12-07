using AutoMapper;
using AutoMapper.QueryableExtensions;
using HotelListingAPI.Contract;
using HotelListingAPI.Data;
using HotelListingAPI.DTOs.Hotel;
using Microsoft.EntityFrameworkCore;
using System.Linq;

namespace HotelListingAPI.ServiceLayer;

public class HotelsService(HotelListingDbContext context, IMapper mapper) : IHotelsService
{
	public async Task<IEnumerable<GetHotelDto>> GetHotelsAsync()
	{
		var hotels = await context.Hotels
			.Include(q => q.Country)
			.Select(h => new GetHotelDto(h.Id, h.Name, h.Address, h.Rating, h.CountryId,h.Country!.Name)).ToListAsync();
		return hotels;
	}
	public async Task<GetHotelDto> GetHotelAsync(int id)
	{
		//select h.Id,h.Name,h.Address, h.Ratings from hotels h
		//left join Countries  c on h.CountryId = c.countryId
		// where h
		//   .Id = @id
		var hotel = await context.Hotels
						.Where(h => h.Id == id)
						.Include(q => q.Country)
						.ProjectTo<GetHotelDto>(mapper.ConfigurationProvider)
						.FirstOrDefaultAsync();
		return hotel ?? null;
	}
	public async Task<GetHotelDto> CreateHotelAsync(CreateHotelDto hotelDto)
	{
		var hotel = mapper.Map<Hotel>(hotelDto);
		//var hotel = new Hotel
		//{
		//	Name = hotelDto.Name,
		//	Address = hotelDto.Address,
		//	Rating = hotelDto.Rating,
		//	CountryId = hotelDto.CountryId
		//};
		await context.Hotels.AddAsync(hotel);
		await context.SaveChangesAsync();
		var returnObj = mapper.Map<GetHotelDto>(hotel);
		return returnObj;
		//return new GetHotelDto
		//(
		//	hotel.Id,
		//	hotel.Name,
		//	hotel.Address,
		//	hotel.Rating,
		//	hotel.CountryId,
		//	string.Empty
		//);
	}
	public async Task UpdateHotelAsync(int id, UpdateHotelDto updateDto)
	{
		var hotel = await context.Hotels.FindAsync(id) ?? throw new Exception("Hotel not found");
		var hotelToUpdate = mapper.Map(updateDto, hotel);	 
		//hotel.Name = updateDto.Name;
		//hotel.Address = updateDto.Address;
		//hotel.Rating = updateDto.Rating;
		//hotel.CountryId = updateDto.CountryId;

		context.Entry(hotel).State = EntityState.Modified;

		context.Hotels.Update(hotel);
		await context.SaveChangesAsync();
	}
	public async Task DeleteHotelAsync(int id)
	{
		//way 1
		//var hotel = await context.Hotels.FindAsync(id) ?? throw new Exception("Hotel not found");
		//context.Hotels.Remove(hotel);
		//await context.SaveChangesAsync();
		//way 2
		var hotel = await context.Hotels
					.Where(q => q.Id == id)
					.ExecuteDeleteAsync();
	}
	public async Task<bool> HotelExistsAsync(string name)
	{
		return await context.Hotels.AnyAsync(e => e.Name == name);
	}
	public async Task<bool> HotelExistsAsync(int id)
	{
		return await context.Hotels.AnyAsync(e => e.Id == id);
	}
}
