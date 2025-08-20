using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CountryTask.Domain.Entities;

namespace CountryTask.Application.IRepository
{
    public interface ICountryRepo
    {
        Task<List<Country>> GetAllCountries();
        Task<Country> GetCountryById(int id);
        Task AddNewCountry(Country country);
        Task DeleteCountryById(int id);
        Task SoftDeleteById(int id);
        Task UpdateCountryById(Country country);
    }
}
