using AutoFixture;
using CRUDExample.Controllers;
using FluentAssertions;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Moq;
using ServiceContracts.Contracts;
using ServiceContracts.DTOs;
using ServiceContracts.Enums;

namespace CRUDTests
{
    public class PersonsControllerTest
    {
        private readonly IPersonsService _personsService;
        private readonly ICountriesService _countriesService;
        private readonly ILogger<PersonsController> _logger;

        private readonly Mock<ICountriesService> _countriesServiceMock;
        private readonly Mock<IPersonsService> _personsServiceMock;
        private readonly Mock<ILogger<PersonsController>> _loggerMock;

        private readonly Fixture _fixture;

        public PersonsControllerTest()
        {
            _fixture = new Fixture();

            _countriesServiceMock = new Mock<ICountriesService>();
            _personsServiceMock = new Mock<IPersonsService>();
            _loggerMock = new Mock<ILogger<PersonsController>>();

            _countriesService = _countriesServiceMock.Object;
            _personsService = _personsServiceMock.Object;
            _logger = _loggerMock.Object;
        }


        #region Index

        [Fact]
        public async Task Index_ShouldReturnIndexViewWithPersonsList()
        {
            // Arrange 
            List<PersonResponse> persons_response_list = _fixture.Create<List<PersonResponse>>();

            PersonsController personsController = new PersonsController(_personsService, _countriesService, _logger);

            _personsServiceMock
                .Setup(x => x.GetFilteredPersons(It.IsAny<string>(), It.IsAny<string>()))
                .ReturnsAsync(persons_response_list);

            _personsServiceMock
                .Setup(x => x.GetSortedPersons(It.IsAny<List<PersonResponse>>(), It.IsAny<string>(), It.IsAny<SortOrderOptions>()))
                .ReturnsAsync(persons_response_list);

            // Act
            IActionResult result = await personsController.Index(_fixture.Create<string>(), _fixture.Create<string>(), _fixture.Create<string>(), _fixture.Create<SortOrderOptions>());

            // Assert
            ViewResult viewResult = Assert.IsType<ViewResult>(result);
            viewResult.ViewData.Model.Should().BeAssignableTo<IEnumerable<PersonResponse>>();
            viewResult.ViewData.Model.Should().Be(persons_response_list);
        }

        #endregion

        #region Create

        [Fact]
        public async Task Create_IfNoModelErrors_ToReturnRedirectToIndexView()
        {
            // Arrange 
            PersonAddRequest person_add_request = _fixture.Create<PersonAddRequest>();

            PersonResponse person_response = _fixture.Create<PersonResponse>();

            List<CountryResponse> countries = _fixture.Create<List<CountryResponse>>();

            PersonsController personsController = new PersonsController(_personsService, _countriesService, _logger);

            _countriesServiceMock
                .Setup(x => x.GetAllCountries())
                .ReturnsAsync(countries);

            _personsServiceMock
                .Setup(x => x.AddPerson(It.IsAny<PersonAddRequest>()))
                .ReturnsAsync(person_response);

            // Act
            IActionResult result = await personsController.Create(person_add_request);

            // Assert
            RedirectToActionResult redirectResult = Assert.IsType<RedirectToActionResult>(result);
            redirectResult.ActionName.Should().Be("Index");
        }

        #endregion

        #region Update
        [Fact]
        public async Task Update_IfNoModelErrors_ToReturnRedirectToIndexView()
        {
            // Arrange 
            PersonUpdateRequest person_update_request = _fixture.Create<PersonUpdateRequest>();

            PersonResponse person_response = _fixture.Create<PersonResponse>();

            PersonsController personsController = new PersonsController(_personsService, _countriesService, _logger);

            _personsServiceMock
                .Setup(x => x.GetPersonById(It.IsAny<Guid>()))
                .ReturnsAsync(person_response);

            _personsServiceMock
                .Setup(x => x.UpdatePerson(It.IsAny<PersonUpdateRequest>()))
                .ReturnsAsync(person_response);

            // Act
            IActionResult result = await personsController.Update(person_update_request);

            // Assert
            RedirectToActionResult redirectResult = Assert.IsType<RedirectToActionResult>(result);
            redirectResult.ActionName.Should().Be("Index");
        }

        #endregion

        #region Delete

        [Fact]
        public async Task Delete_IfPersonNotFound_ToReturnRedirectToIndexView()
        {
            // Arrange 
            Guid personID = Guid.NewGuid();

            PersonsController personsController = new PersonsController(_personsService, _countriesService, _logger);

            _personsServiceMock
                .Setup(x => x.GetPersonById(It.IsAny<Guid>()))
                .ReturnsAsync(null as PersonResponse);

            // Act
            IActionResult result = await personsController.Delete(personID);

            // Assert
            RedirectToActionResult redirectResult = Assert.IsType<RedirectToActionResult>(result);
            redirectResult.ActionName.Should().Be("Index");
        }

        [Fact]
        public async Task Delete_IfPersonFound_ToReturnRedirectToIndexView()
        {
            // Arrange 
            PersonResponse person_response = _fixture.Create<PersonResponse>();

            PersonsController personsController = new PersonsController(_personsService, _countriesService, _logger);

            _personsServiceMock
                .Setup(x => x.GetPersonById(It.IsAny<Guid>()))
                .ReturnsAsync(person_response);

            _personsServiceMock
                .Setup(x => x.DeletePerson(It.IsAny<Guid>()))
                .ReturnsAsync(true);

            // Act
            IActionResult result = await personsController.Delete(person_response);

            // Assert
            RedirectToActionResult redirectResult = Assert.IsType<RedirectToActionResult>(result);
            redirectResult.ActionName.Should().Be("Index");
        }

        #endregion
    }
}
