using AutoFixture;
using Entities;
using EntityFrameworkCoreMock;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Moq;
using RepositoryContracts;
using ServiceContracts.Contracts;
using ServiceContracts.DTOs;
using Services;

namespace CRUDTests
{
    public class CountriesServiceTest
    {
        private readonly ICountriesService _countryService;
        private readonly ICountriesRepository _countriesRepository;
        private readonly Mock<ICountriesRepository> _countriesRepositoryMock;
        private readonly IFixture _fixture;

        public CountriesServiceTest()
        {
            _fixture = new Fixture();

            _countriesRepositoryMock = new Mock<ICountriesRepository>();
            _countriesRepository = _countriesRepositoryMock.Object;

            var countriesInitialData = new List<Country>();

            DbContextMock<AppDbContext> dbContextMock = new DbContextMock<AppDbContext>(new DbContextOptionsBuilder<AppDbContext>().Options);

            var dbContext = dbContextMock.Object;

            dbContextMock.CreateDbSetMock(x => x.Countries, countriesInitialData);

            _countryService = new CountriesService(_countriesRepository);
        }

        #region AddCountry 

        // When CountryAddRequest is null, AddCountry should throw ArgumentNullException
        [Fact]
        public async Task AddCountry_NullCountry_ToBeArgumentNullException()
        {
            // Arrange
            CountryAddRequest? countryAddRequest = null;

            // Act
            Func<Task> action = async () => await _countryService.AddCountry(countryAddRequest);

            // Assert
            await action.Should().ThrowAsync<ArgumentNullException>();
        }

        // When CountryName is null or empty, AddCountry should throw ArgumentException
        [Fact]
        public async Task AddCountry_CountryNameIsNull_ToBeArgumentException()
        {
            // Arrange
            CountryAddRequest? countryAddRequest = _fixture.Build<CountryAddRequest>()
                .With(x => x.CountryName, null as string)
                .Create();

            // Act
            Func<Task> action = async () => await _countryService.AddCountry(countryAddRequest);

            // Assert
            await action.Should().ThrowAsync<ArgumentException>();
        }


        // When CountryName is duplicate, AddCountry should throw ArgumentException
        [Fact]
        public async Task AddCountry_DuplicateCountryName_ToBeArgumentException()
        {
            // Arrange
            CountryAddRequest? countryAddRequest1 = _fixture.Build<CountryAddRequest>()
                .With(x => x.CountryName, "USA")
                .Create();

            CountryAddRequest? countryAddRequest2 = _fixture.Build<CountryAddRequest>()
                .With(x => x.CountryName, "USA")
                .Create();

            Country country1 = countryAddRequest1.ToCountry();
            country1.CountryID = Guid.NewGuid();

            _countriesRepositoryMock.Setup(x => x.GetCountryByName(It.IsAny<string>()))
                .ReturnsAsync(null as Country);
            _countriesRepositoryMock.Setup(x => x.AddCountry(It.IsAny<Country>()))
                .ReturnsAsync(country1);

            await _countryService.AddCountry(countryAddRequest1);

            _countriesRepositoryMock.Setup(x => x.GetCountryByName("USA"))
                .ReturnsAsync(country1);

            // Act
            Func<Task> action = async () => await _countryService.AddCountry(countryAddRequest2);

            // Assert
            await action.Should().ThrowAsync<ArgumentException>();
        }

        // When valid CountryAddRequest is provided, AddCountry should add the country
        [Fact]
        public async Task AddCountry_ProperCountryDetails_ToBeSuccessful()
        {
            // Arrange
            CountryAddRequest? countryAddRequest = _fixture.Create<CountryAddRequest>();
            Country country = countryAddRequest.ToCountry();
            CountryResponse countryResponseExpected = country.ToCountryResponse();

            _countriesRepositoryMock.Setup(x => x.GetCountryByName(It.IsAny<string>()))
                .ReturnsAsync(null as Country);
            _countriesRepositoryMock.Setup(x => x.AddCountry(It.IsAny<Country>()))
                .ReturnsAsync(country);

            // Act
            CountryResponse countryResponseFromAdd = await _countryService.AddCountry(countryAddRequest);
            countryResponseExpected.CountryID = countryResponseFromAdd.CountryID;

            // Assert
            countryResponseFromAdd.CountryID.Should().NotBe(Guid.Empty);
            countryResponseFromAdd.Should().Be(countryResponseExpected);
        }

        #endregion

        #region GetAllCountries

        // When no countries are available, GetAllCountries should return an empty list
        [Fact]
        public async Task GetAllCountries_EmptyList_ToBeEmpty()
        {
            // Arrange
            _countriesRepositoryMock.Setup(x => x.GetAllCountries()).ReturnsAsync(new List<Country>());

            // Act
            List<CountryResponse> actualCountryResponseList = await _countryService.GetAllCountries();

            // Assert
            actualCountryResponseList.Should().BeEmpty();
        }

        [Fact]
        public async Task GetAllCountries_AddFewCountries_ToBeSuccessful()
        {
            // Arrange
            List<CountryAddRequest> countryRequestList = new List<CountryAddRequest>()
            {
                _fixture.Build<CountryAddRequest>().With(x => x.CountryName, "USA").Create(),
                _fixture.Build<CountryAddRequest>().With(x => x.CountryName, "UK").Create(),
            };

            List<Country> countries = new List<Country>();
            List<CountryResponse> countriesListFromAddCountry = new List<CountryResponse>();

            foreach (var countryRequest in countryRequestList)
            {
                Country country = countryRequest.ToCountry();
                country.CountryID = Guid.NewGuid();
                countries.Add(country);
                countriesListFromAddCountry.Add(country.ToCountryResponse());
            }

            _countriesRepositoryMock.SetupSequence(x => x.GetCountryByName(It.IsAny<string>()))
                .ReturnsAsync(null as Country)
                .ReturnsAsync(null as Country);

            _countriesRepositoryMock.SetupSequence(x => x.AddCountry(It.IsAny<Country>()))
                .ReturnsAsync(countries[0])
                .ReturnsAsync(countries[1]);

            _countriesRepositoryMock.Setup(x => x.GetAllCountries()).ReturnsAsync(countries);

            // Act
            foreach (var countryRequest in countryRequestList)
            {
                await _countryService.AddCountry(countryRequest);
            }

            List<CountryResponse> actualCountryResponseList = await _countryService.GetAllCountries();

            // Assert
            actualCountryResponseList.Should().BeEquivalentTo(countriesListFromAddCountry);
        }
        #endregion

        #region GetCountryById

        [Fact]
        public async Task GetCountryById_NullCountryId_ToBeNull()
        {
            // Arrange
            Guid? countryId = null;

            // Act
            CountryResponse? countryResponse = await _countryService.GetCountryById(countryId ?? Guid.Empty);

            // Assert
            countryResponse.Should().BeNull();
        }

        // When valid countryId is provided, GetCountryById should return the corresponding CountryResponse
        [Fact]
        public async Task GetCountryById_ValidCountryId_ToBeSuccessful()
        {
            // Arrange
            Country country = _fixture.Build<Country>()
                .With(x => x.CountryID, Guid.NewGuid())
                .With(x => x.Persons, null as ICollection<Person>)
                .Create();
            CountryResponse countryResponseExpected = country.ToCountryResponse();

            _countriesRepositoryMock.Setup(x => x.GetCountryByID(It.IsAny<Guid>()))
                .ReturnsAsync(country);

            // Act
            CountryResponse? countryResponseFromGet = await _countryService.GetCountryById(country.CountryID);

            // Assert
            countryResponseFromGet.Should().Be(countryResponseExpected);
        }
        #endregion
    }
}
