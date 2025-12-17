using Entities;
using Microsoft.EntityFrameworkCore;
using RepositoryContracts;

namespace Repositories
{
    public class CountriesRepository(AppDbContext appDbContext) : ICountriesRepository
    {
        public async Task<Country> AddCountry(Country country)
        {
            await appDbContext.AddAsync(country);
            await appDbContext.SaveChangesAsync();

            return country;
        }

        public async Task<List<Country>> GetAllCountries()
        {
            return await appDbContext.Countries.ToListAsync();
        }

        public async Task<Country?> GetCountryByID(Guid countryID)
        {
            return await appDbContext.Countries.FirstOrDefaultAsync(country => country.CountryID == countryID);
        }

        public async Task<Country?> GetCountryByName(string countryName)
        {
            return await appDbContext.Countries.FirstOrDefaultAsync(country => country.CountryName == countryName);
        }
    }
}
