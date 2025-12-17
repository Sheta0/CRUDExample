using Entities;
using RepositoryContracts;
using ServiceContracts.Contracts;
using ServiceContracts.DTOs;

namespace Services
{
    public class CountriesService(ICountriesRepository countriesRepository) : ICountriesService
    {

        public async Task<CountryResponse> AddCountry(CountryAddRequest? countryAddRequest)
        {
            // Validate that countryAddRequest is not null
            if (countryAddRequest == null)
            {
                throw new ArgumentNullException(nameof(countryAddRequest));
            }

            // Validate that CountryName is not null or empty
            if (string.IsNullOrEmpty(countryAddRequest.CountryName))
            {
                throw new ArgumentException("Country name cannot be null or empty.", nameof(countryAddRequest.CountryName));
            }

            // Validate that country name is not duplicate
            if (await countriesRepository.GetCountryByName(countryAddRequest.CountryName) != null)
            {
                throw new ArgumentException("Country with the same name already exists.");
            }

            // Convert CountryAddRequest to Country entity
            Country country = countryAddRequest.ToCountry();

            // Assign a new GUID as CountryID
            country.CountryID = Guid.NewGuid();

            // Add the new country using repository
            await countriesRepository.AddCountry(country);

            // Convert the added Country entity to CountryResponse DTO
            return country.ToCountryResponse();
        }

        public async Task<List<CountryResponse>> GetAllCountries()
        {
            var countries = await countriesRepository.GetAllCountries();
            return countries.Select(country => country.ToCountryResponse()).ToList();
        }

        public async Task<CountryResponse?> GetCountryById(Guid? countryId)
        {
            if (countryId == null)
                return null;

            Country? country = await countriesRepository.GetCountryByID(countryId.Value);
            if (country is null)
                return null;

            CountryResponse countryResponse = country.ToCountryResponse();
            return countryResponse;
        }
    }
}
