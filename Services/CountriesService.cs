using Entities;
using ServiceContracts.Contracts;
using ServiceContracts.DTOs;

namespace Services
{
    public class CountriesService : ICountriesService
    {
        private readonly List<Country> _countries;

        public CountriesService(bool initialize = true)
        {
            _countries = new List<Country>();

            if (initialize)
            {
                _countries.AddRange(new List<Country> {
                        new Country() { CountryID = Guid.Parse("85f4be36-720e-4f1d-9a1d-52604acc38b8"), CountryName = "USA" },
                        new Country() { CountryID = Guid.Parse("9d2bb54b-a0fc-405b-8880-e65fbc64a583"), CountryName = "UK" },
                        new Country() { CountryID = Guid.Parse("f078bc7b-8043-4053-bf0d-8f3b8239c1c7"), CountryName = "Japan" },
                        new Country() { CountryID = Guid.Parse("c5f8328d-fbea-441f-be06-f7f86e89eb45"), CountryName = "South Korea" },
                        new Country() { CountryID = Guid.Parse("0da1df54-bae5-4663-91e1-e396e43516a8"), CountryName = "Egypt" }
                });
            }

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
