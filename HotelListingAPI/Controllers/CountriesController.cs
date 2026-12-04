using HotelListingAPI.Contract;
using HotelListingAPI.Data;
using HotelListingAPI.DTOs.Country;
using Microsoft.AspNetCore.Mvc;

namespace HotelListingAPI.Controllers;

[Route("api/[controller]")]
[ApiController]
public class CountriesController(ICountriesService countriesService) : ControllerBase
{

	// GET: api/Countries
	[HttpGet]
	public async Task<ActionResult<IEnumerable<GetCountriesDto>>> GetCountries()
	{
		var countries = await countriesService.GetCountriesAsync();

		return Ok(countries);
	}

	// GET: api/Countries/5
	[HttpGet("{id}")]
	public async Task<ActionResult<GetCountryDto>> GetCountry(int id)
	{
		var country = await countriesService.GetCountryAsync(id);

		return country;
	}

	// PUT: api/Countries/5
	// To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
	[HttpPut("{id}")]
	public async Task<IActionResult> PutCountry(int id, UpdateCountryDto updateDto)
	{
		if (id != updateDto.Id)
		{
			return BadRequest();
		}
		await countriesService.UpdateCountryAsync(id, updateDto);
		//update the country here


		return NoContent();
	}

	// POST: api/Countries
	// To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
	[HttpPost]
	public async Task<ActionResult<Country>> PostCountry(CreateCountryDto createDto)
	{
		var resultDto = await countriesService.CreateCountryAsync(createDto);

		return CreatedAtAction("GetCountry", new { id = resultDto.Id }, resultDto);
	}

	// DELETE: api/Countries/5
	[HttpDelete("{id}")]
	public async Task<IActionResult> DeleteCountry(int id)
	{
		await countriesService.DeleteCountryAsync(id);

		return NoContent();
	}


}
