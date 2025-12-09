using ServiceContracts.Contracts;
using ServiceContracts.DTOs;
using Services;

namespace CRUDTests
{
    public class CountriesServiceTest
    {
        private readonly ICountriesService _countryService;

        public CountriesServiceTest()
        {
            _countryService = new CountriesService(false);
        }

        #region AddCountry 

        // When CountryAddRequest is null, AddCountry should throw ArgumentNullException
        [Fact]
        public void AddCountry_NullCountry()
        {
            // Arrange
            CountryAddRequest? countryAddRequest = null;

            // Assert & Act
            Assert.Throws<ArgumentNullException>(() => _countryService.AddCountry(countryAddRequest));

        }

        // When CountryName is null or empty, AddCountry should throw ArgumentException
        [Fact]
        public void AddCountry_CountryNameIsNull()
        {
            // Arrange
            CountryAddRequest? countryAddRequest = new CountryAddRequest
            {
                CountryName = null
            };

            // Assert & Act
            Assert.Throws<ArgumentException>(() => _countryService.AddCountry(countryAddRequest));

        }


        // When CountryName is duplicate, AddCountry should throw ArgumentException
        [Fact]
        public void AddCountry_DuplicateCountryName()
        {
            // Arrange
            CountryAddRequest? countryAddRequest1 = new CountryAddRequest()
            {
                CountryName = "USA"
            };

            CountryAddRequest? countryAddRequest2 = new CountryAddRequest()
            {
                CountryName = "USA"
            };

            // Assert & Act
            Assert.Throws<ArgumentException>(() =>
            {
                _countryService.AddCountry(countryAddRequest1);
                _countryService.AddCountry(countryAddRequest2);
            });
        }

        // When valid CountryAddRequest is provided, AddCountry should add the country
        [Fact]
        public void AddCountry_ProperCountryDetails()
        {
            // Arrange
            CountryAddRequest? countryAddRequest = new CountryAddRequest() { CountryName = "South Korea" };

            // Act
            CountryResponse countryResponse = _countryService.AddCountry(countryAddRequest);

            List<CountryResponse> countriesFromGetAllCountries = _countryService.GetAllCountries();

            // Assert
            Assert.True(countryResponse.CountryID != Guid.Empty);
            Assert.Contains(countryResponse, countriesFromGetAllCountries);
        }

        #endregion

        #region GetAllCountries

        // When no countries are available, GetAllCountries should return an empty list
        [Fact]
        public void GetAllCountries_EmptyList()
        {
            // Acts
            List<CountryResponse> actualCountryResponseList = _countryService.GetAllCountries();

            // Assert
            Assert.Empty(actualCountryResponseList);
        }

        [Fact]
        public void GetAllCountries_AddFewCountries()
        {
            List<CountryAddRequest> countryResuestList = new List<CountryAddRequest>()
            {
                new CountryAddRequest() { CountryName = "USA" },
                new CountryAddRequest() { CountryName = "UK" },
            };

            // Act
            List<CountryResponse> countriesListFromAddCountry = new List<CountryResponse>();
            foreach (var countryRequest in countryResuestList)
            {
                countriesListFromAddCountry.Add(_countryService.AddCountry(countryRequest));
            }

            List<CountryResponse> actualCountryResponseList = _countryService.GetAllCountries();

            // Assert
            foreach (var expectedCountry in countriesListFromAddCountry)
            {
                Assert.Contains(expectedCountry, actualCountryResponseList);
            }
        }
        #endregion

        #region GeyCountryById

        [Fact]
        public void GetCountryById_NullCountryId()
        {
            // Arrange
            Guid? countryId = null;

            // Act
            CountryResponse? countryResponse = _countryService.GetCountryById(countryId ?? Guid.Empty);

            // Assert
            Assert.Null(countryResponse);
        }



        // When valid countryId is provided, GetCountryById should return the corresponding CountryResponse
        [Fact]
        public void GetCountryById_ValidCountryId()
        {
            // Arrange
            CountryAddRequest? countryAddRequest = new CountryAddRequest() { CountryName = "China" };
            CountryResponse countryResponseFromAdd = _countryService.AddCountry(countryAddRequest);

            // Act
            CountryResponse? countryResponseFromGet = _countryService.GetCountryById(countryResponseFromAdd.CountryID);

            // Assert
            Assert.Equal(countryResponseFromAdd, countryResponseFromGet);
        }
        #endregion
    }
}
