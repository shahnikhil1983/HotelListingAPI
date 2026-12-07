
using HotelListingAPI.Contract;
using HotelListingAPI.Data;
using HotelListingAPI.MappingProfiles;
using HotelListingAPI.ServiceLayer;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
var connectionStgring = builder.Configuration.GetConnectionString("HotelListingDbConnectionString");
builder.Services.AddDbContext<HotelListingDbContext>(options => options.UseSqlServer(connectionStgring));

builder.Services.AddScoped<ICountriesService, CountriesService>();
builder.Services.AddScoped<IHotelsService, HotelsService>();

builder.Services.AddAutoMapper(cfg =>
{
	cfg.AddProfile<HotelMappingProfile>();  	  
	cfg.AddProfile<CountryMappingProfile>();
});


builder.Services.AddControllers().AddJsonOptions(options =>
{
    options.JsonSerializerOptions.ReferenceHandler = System.Text.Json.Serialization.ReferenceHandler.IgnoreCycles;
});
// Register OpenAPI document
builder.Services.AddOpenApi("v1");

var app = builder.Build();


if (app.Environment.IsDevelopment())
{
	app.MapOpenApi();
}

// Configure the HTTP request pipeline.

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
