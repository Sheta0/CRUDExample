using Entities;
using ServiceContracts.Contracts;
using ServiceContracts.DTOs;

namespace Services
{
    public class CountriesService : ICountriesService
    {
        private readonly List<Country> _countries;

        public CountriesService()
        {
            _countries = new List<Country>();
        }
        public CountryResponse AddCountry(CountryAddRequest? countryAddRequest)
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
            if (_countries.Any(c => c.CountryName == countryAddRequest.CountryName))
            {
                throw new ArgumentException("Country with the same name already exists.");
            }

            // Convert CountryAddRequest to Country entity
            Country country = countryAddRequest.ToCountry();

            // Assign a new GUID as CountryID
            country.CountryID = Guid.NewGuid();

            // Add the new country to the in-memory list
            _countries.Add(country);

            // Convert the added Country entity to CountryResponse DTO
            return country.ToCountryResponse();
        }

        public List<CountryResponse> GetAllCountries()
        {
            return _countries.Select(country => country.ToCountryResponse()).ToList();
        }

        public CountryResponse? GetCountryById(Guid? countryId)
        {
            if (countryId == null)
                return null;

            Country? country = _countries.FirstOrDefault(c => c.CountryID == countryId);
            if (country is null)
                return null;

            CountryResponse countryResponse = country.ToCountryResponse();
            return countryResponse;
        }
    }
}
