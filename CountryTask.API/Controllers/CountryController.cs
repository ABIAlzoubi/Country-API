using System.Data;
using System.Diagnostics.Metrics;
using CountryTask.Application.IServices;
using CountryTask.Domain.Entities;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;

namespace CountryTask.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CountryController : ControllerBase
    {
        private readonly ICountryService _countryService;

        public CountryController(ICountryService countryService)
        {
            _countryService = countryService;
        }



        [HttpGet]
        public async Task<IActionResult> GetAllCountries()
        {
            try {
                var result = await _countryService.GetAllCountries();
                if (result==null || !result.Any()) {
                    return NoContent();
                }
                return Ok(result);


            }
            catch {
                return BadRequest("Failed to Load Countries");
            }
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetCountryById(int id)
        {
            try
            {

                if (id <= 0)
                    return BadRequest("Invalid Country ID");

                var result = await _countryService.GetCountryById(id);
                
                if (result == null) return NotFound();

                return Ok(result);
            }
            catch
            {
                return BadRequest("Failed to Get Country");
            }
        }

        [HttpPost]
        public async Task<IActionResult> AddNewCountry(Country country)
        {
            try
            {
                await _countryService.AddNewCountry(country);
                return Ok(new { message = "Country has been Added" });
                
            }
            catch (ArgumentException ex)
            {
                return BadRequest(ex.Message);
            }
            catch (DuplicateNameException ex)
            {
                return Conflict(ex.Message);
            }
            catch
            {
                return BadRequest("Failed to Add country");
            }
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteCountryById(int id)
        {
            try
            {
                if (id <= 0)
                    return BadRequest("Invalid Country ID");

                await _countryService.DeleteCountryById(id);
                return Ok(new { message = "Country has been Deleted" });
            }
            catch (ArgumentException ex)
            {
                return BadRequest(ex.Message);
            }
            catch (KeyNotFoundException ex) 
            {
                return BadRequest(ex.Message);
            }
            catch
            {
                return BadRequest("Failed to Deleted country");
            }
        }

        [HttpPut]
        [Route("SoftDelete/{id}")]
        public async Task<IActionResult> SoftDeleteById(int id) 
        {
            try
            {
                if (id <= 0)
                    return BadRequest("Invalid Country ID");

                await _countryService.SoftDeleteById(id);
                return Ok(new { message = "Country has been Soft Deleted" });
            }
            catch (ArgumentException ex)
            {
                return BadRequest(ex.Message);
            }
            catch (KeyNotFoundException ex)
            {
                return BadRequest(ex.Message);
            }
            catch
            {
                return BadRequest("Failed to Soft Deleted country");
            }

        }


        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateCountryById(int id, [FromBody] Country country)
        {
            try
            {
                if (id <= 0)
                    return BadRequest("Invalid Country ID");

                await _countryService.UpdateCountryById(id, country);

                return Ok(new { message = "Counter Has been Updated" });
            }
            catch (ArgumentException ex)
            {
                return BadRequest(ex.Message);
            }
            catch (DuplicateNameException ex)
            {
                return Conflict(ex.Message);
            }
            catch
            {
                return BadRequest("Failed to Update country");
            }
        }
    }
}
