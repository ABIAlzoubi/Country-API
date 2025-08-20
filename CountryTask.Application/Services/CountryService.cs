using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CountryTask.Application.IRepository;
using CountryTask.Application.IServices;
using CountryTask.Application.Validation;
using CountryTask.Domain.Entities;

namespace CountryTask.Application.Services
{
    public class CountryService : ICountryService
    {
        private readonly ICountryRepo _countryRepo;
        private readonly NotEmptyService _notEmptyService;

        public CountryService(ICountryRepo countryRepo, NotEmptyService notEmptyService)
        {
            _countryRepo = countryRepo;
            _notEmptyService = notEmptyService;
        }

        public async Task<List<Country>> GetAllCountries(){
            return await _countryRepo.GetAllCountries();
        }

        public async Task<Country> GetCountryById(int id) {
            return await _countryRepo.GetCountryById(id);
        }

        public async Task AddNewCountry(Country country) {
            ArgumentNullException.ThrowIfNull(country);

            var existingCountry = await _countryRepo.GetCountryById(country.Id);

            if (existingCountry != null)
            {
                throw new Exception($"Country with Id {country.Id} Already Exists.");
            }

            var allCountries = await _countryRepo.GetAllCountries();
            
            if (allCountries.Any(c => c.Name.Equals(country.Name, StringComparison.OrdinalIgnoreCase)))
                throw new ArgumentException($"Country name '{country.Name}' already exists.");

            if (allCountries.Any(c => c.Code.Equals(country.Code, StringComparison.OrdinalIgnoreCase)))
                throw new ArgumentException($"Country code '{country.Code}' already exists.");

            if (_notEmptyService.IsEmpty(country.Code) || _notEmptyService.IsEmpty(country.Name))
                throw new ArgumentException("Name and Code are required");

            if (country.Code.Length > 5)
                throw new ArgumentException("Code must be at Most 5 characters long.");


            await _countryRepo.AddNewCountry(country);

        }

        public async Task DeleteCountryById(int id) {
            if (id <= 0) {
                throw new ArgumentException("invalid id");
            }

            var existingCountry = await _countryRepo.GetCountryById(id);

            if (existingCountry == null)
            {
                throw new KeyNotFoundException($"Country with Id {id} not found.");
            }

            await _countryRepo.DeleteCountryById(id);
        }

        public async Task SoftDeleteById(int id) {
            if(id <= 0) {
                throw new ArgumentException("invalid id");
            }

            var existingCountry = await _countryRepo.GetCountryById(id);

            if (existingCountry == null)
            {
                throw new KeyNotFoundException($"Country with Id {id} not found.");
            }

            await _countryRepo.SoftDeleteById(id);
        }

        public async Task UpdateCountryById(int id, Country country) {

            ArgumentNullException.ThrowIfNull(country);

            var existingCountry = await _countryRepo.GetCountryById(id);
            
            if (existingCountry == null)
            {
                throw new KeyNotFoundException($"Country with Id {id} not found.");
            }
            var allCountries = await _countryRepo.GetAllCountries();

            if (allCountries.Any(c =>
                c.Id != id && c.Name.Equals(country.Name, StringComparison.OrdinalIgnoreCase)))
                throw new ArgumentException($"Country name '{country.Name}' already exists.");

            if (allCountries.Any(c =>
                c.Id != id && c.Code.Equals(country.Code, StringComparison.OrdinalIgnoreCase)))
                throw new ArgumentException($"Country code '{country.Code}' already exists.");

            if (_notEmptyService.IsEmpty(country.Code) || _notEmptyService.IsEmpty(country.Name))
                throw new ArgumentException("Name and Code are required");
            
            if (country.Code.Length > 5)
                throw new ArgumentException("Code must be at Most 5 characters long.");
            


            existingCountry.Name = country.Name;
            existingCountry.Code = country.Code;

            await _countryRepo.UpdateCountryById(existingCountry);
        }
    }
}
