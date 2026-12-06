
using HotelListingAPI.Contract;
using HotelListingAPI.Data;
using HotelListingAPI.DTOs.Hotel;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace HotelListingAPI.Controllers;

[Route("api/[controller]")]
[ApiController]
public class HotelsController(IHotelsService hotelService) : ControllerBase
{

	// GET: api/Hotels
	[HttpGet]
	public async Task<ActionResult<IEnumerable<GetHotelDto>>> GetHotels()
	{
		//select * from hotels left join Countries on hotels.CountryId = countries.Id
		var hotels = await hotelService.GetHotelsAsync();
		return Ok(hotels);
	}

	// GET: api/Hotels/5
	[HttpGet("{id}")]
	public async Task<ActionResult<GetHotelDto>> GetHotel(int id)
	{

		var hotel = await hotelService.GetHotelAsync(id);

		if (hotel == null)
		{
			return NotFound();
		}

		return hotel;
	}

	// PUT: api/Hotels/5
	// To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
	[HttpPut("{id}")]
	public async Task<IActionResult> PutHotel(int id, UpdateHotelDto updateDto)
	{
		if (id != updateDto.Id)
		{
			return BadRequest();
		}
		try
		{
			await hotelService.UpdateHotelAsync(id, updateDto);
		}
		catch (DbUpdateConcurrencyException)
		{
			if (!await hotelService.HotelExistsAsync(id))
			{
				return NotFound();
			}
			else
			{
				throw;
			}
		}
		return NoContent();
	}

	// POST: api/Hotels
	// To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
	[HttpPost]
	public async Task<ActionResult<Hotel>> PostHotel(CreateHotelDto createDto)
	{
		var hotel = await hotelService.CreateHotelAsync(createDto);

		return CreatedAtAction("GetHotel", new { id = hotel.Id }, hotel);
	}

	// DELETE: api/Hotels/5
	[HttpDelete("{id}")]
	public async Task<IActionResult> DeleteHotel(int id)
	{
		await hotelService.DeleteHotelAsync(id);

		return NoContent();
	}
}
