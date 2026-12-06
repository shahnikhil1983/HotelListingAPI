using HotelListingAPI.DTOs.Hotel;

namespace HotelListingAPI.Contract
{
	public interface IHotelsService
	{
		Task<GetHotelDto> CreateHotelAsync(CreateHotelDto hotelDto);
		Task DeleteHotelAsync(int id);
		Task<GetHotelDto> GetHotelAsync(int id);
		Task<IEnumerable<GetHotelDto>> GetHotelsAsync();
		Task<bool> HotelExistsAsync(int id);
		Task<bool> HotelExistsAsync(string name);
		Task UpdateHotelAsync(int id, UpdateHotelDto updateDto);
	}
}