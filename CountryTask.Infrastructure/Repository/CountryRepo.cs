using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CountryTask.Domain.Entities;
using CountryTask.Infrastructure.Data;
using CountryTask.Application.IRepository;
using Microsoft.EntityFrameworkCore;

namespace CountryTask.Infrastructure.Repository
{
    public class CountryRepo : ICountryRepo
    {
        private readonly AppDbContext _context;

        public CountryRepo(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<Country>> GetAllCountries() {
            var result = await _context.Countries.ToListAsync();
            return result;
        }

        public async Task<Country> GetCountryById(int id) {
            var result = await _context.Countries.FirstOrDefaultAsync(x => x.Id == id);
            return result!;
        }

        public async Task AddNewCountry(Country country) {
            country.IsDeleted = false;
            _context.Countries.Add(country);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteCountryById(int id)
        {
            var country = await  _context.Countries.FindAsync(id);
            if (country != null) {
                _context.Countries.Remove(country);
                await _context.SaveChangesAsync();
            }
            
        }

        public async Task SoftDeleteById(int id)
        {
            var country= await _context.Countries.FirstOrDefaultAsync(x => x.Id == id);
            if (country != null) {
               country.IsDeleted = true;
               await _context.SaveChangesAsync();
            }
        }

        public async Task UpdateCountryById(Country country) {
            _context.Countries.Update(country);
            await _context.SaveChangesAsync();
        }

    }
}
