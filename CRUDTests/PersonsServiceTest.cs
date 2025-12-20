using AutoFixture;
using Entities;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Moq;
using RepositoryContracts;
using Serilog;
using ServiceContracts.Contracts;
using ServiceContracts.DTOs;
using ServiceContracts.Enums;
using Services;
using System.Linq.Expressions;
using Xunit.Abstractions;

namespace CRUDTests
{
    public class PersonsServiceTest
    {
        private readonly IPersonsService _personsService;
        private readonly ICountriesService _countryService;

        private readonly IPersonsRepository _personsRepository;
        private readonly Mock<IPersonsRepository> _personsRepositoryMock;

        private readonly ICountriesRepository _countriesRepository;
        private readonly Mock<ICountriesRepository> _countriesRepositoryMock;

        private readonly ITestOutputHelper _testOutputHelper;
        private readonly IFixture _fixture;

        public PersonsServiceTest(ITestOutputHelper testOutputHelper)
        {
            _fixture = new Fixture();
            _personsRepositoryMock = new Mock<IPersonsRepository>();
            _personsRepository = _personsRepositoryMock.Object;

            _countriesRepositoryMock = new Mock<ICountriesRepository>();
            _countriesRepository = _countriesRepositoryMock.Object;

            // Configure AutoFixture to generate valid PersonAddRequest objects
            _fixture.Customize<PersonAddRequest>(composer => composer
                .With(x => x.DateOfBirth, () => DateTime.Now.AddYears(-Random.Shared.Next(18, 80)))
                .With(x => x.Email, () => $"{Guid.NewGuid():N}@example.com"));

            // Configure AutoFixture to generate valid Person objects
            _fixture.Customize<Person>(composer => composer
                .With(x => x.DateOfBirth, () => DateTime.Now.AddYears(-Random.Shared.Next(18, 80)))
                .With(x => x.Email, () => $"{Guid.NewGuid():N}@example.com")
                .With(x => x.Country, null as Country)
                .With(x => x.Gender, "Male"));

            var diagnosticContextMock = new Mock<IDiagnosticContext>().Object;
            var loggerMock = new Mock<ILogger<PersonsService>>().Object;

            _countryService = new CountriesService(_countriesRepository);
            _personsService = new PersonsService(_personsRepository, loggerMock, diagnosticContextMock);

            _testOutputHelper = testOutputHelper;
        }

        private List<Person> CreateTestPersons()
        {
            List<Person> persons = new List<Person>()
            {
                _fixture.Create<Person>(),
                _fixture.Create<Person>(),
                _fixture.Create<Person>(),
            };

            return persons;
        }

        #region AddPerson

        // When we supply null value as PersonAddRequest, then it should throw ArgumentNullException
        [Fact]
        public async Task AddPerson_NullPerson_ToBeArgumentNullException()
        {
            // Arrange
            PersonAddRequest? personAddRequest = null;
            // Act
            Func<Task> action = async () => await _personsService.AddPerson(personAddRequest);
            // Assert
            await action.Should().ThrowAsync<ArgumentNullException>();
        }

        // When we supply null value as PersonName, then it should throw ArgumentException
        [Fact]
        public async Task AddPerson_NullPersonName_ToBeArgumentException()
        {
            // Arrange
            PersonAddRequest? personAddRequest = _fixture.Build<PersonAddRequest>()
                .With(x => x.PersonName, null as string)
                .Create();

            Person person = personAddRequest.ToPerson();

            // When PersonsRepository.AddPerson is called, it has to return the same "person" object
            _personsRepositoryMock.Setup(x => x.AddPerson(It.IsAny<Person>())).ReturnsAsync(person);
            // Act
            Func<Task> action = async () => await _personsService.AddPerson(personAddRequest);
            // Assert
            await action.Should().ThrowAsync<ArgumentException>();
        }

        // When we supply proper person details, then it should add the person into the person list and return PersonResponse object with a newly generated PersonID
        [Fact]
        public async Task AddPerson_FullPersonDetails_ToBeSuccessful()
        {
            // Arrange
            PersonAddRequest? personAddRequest = _fixture.Create<PersonAddRequest>();
            Person person = personAddRequest.ToPerson();
            PersonResponse personResponseExpected = person.ToPersonResponse();

            _personsRepositoryMock.Setup(x => x.AddPerson(It.IsAny<Person>())).ReturnsAsync(person);

            // Act 
            PersonResponse? personResponseFromAdd = await _personsService.AddPerson(personAddRequest);
            personResponseExpected.PersonID = personResponseFromAdd.PersonID;

            // Assert
            personResponseFromAdd.PersonID.Should().NotBe(Guid.Empty);
            personResponseFromAdd.Should().Be(personResponseExpected);
        }

        [Fact]
        public async Task AddPerson_AgeLessThan18_ToBeArgumentExceptio()
        {
            // Arrange
            PersonAddRequest? personAddRequest = _fixture.Build<PersonAddRequest>()
                .With(x => x.DateOfBirth, () => DateTime.Now.AddYears(-Random.Shared.Next(0, 18)))
                .Create();
            Person person = personAddRequest.ToPerson();

            // When PersonsRepository.AddPerson is called, it has to return the same "person" object
            _personsRepositoryMock.Setup(x => x.AddPerson(It.IsAny<Person>())).ReturnsAsync(person);

            // Act
            Func<Task> action = async () => await _personsService.AddPerson(personAddRequest);
            // Assert
            await action.Should().ThrowAsync<ArgumentException>();
        }

        #endregion

        #region GetPersonById

        // When we supply null value as personId, then it should return null
        [Fact]
        public async Task GetPersonById_NullPersonId_ToBeNull()
        {
            // Arrange
            Guid? personId = null;

            // Act
            PersonResponse? personResponse = await _personsService.GetPersonById(personId);

            // Assert
            personResponse.Should().BeNull();
        }

        // When we supply a valid personId, it should return the corresponding PersonResponse object
        [Fact]
        public async Task GetPersonById_ValidPersonId_ToBeSuccessful()
        {

            // Arrange
            Person? person = _fixture.Create<Person>();
            PersonResponse personResponseExpected = person.ToPersonResponse();

            _personsRepositoryMock.Setup(x => x.GetPersonByID(It.IsAny<Guid>())).ReturnsAsync(person);
            // Act
            PersonResponse? personResponseFromGet = await _personsService.GetPersonById(person.PersonID)!;

            // Assert
            personResponseFromGet.Should().Be(personResponseExpected);
        }

        #endregion

        #region GetAllPersons

        // When there are no persons in the system, GetAllPersons should return an empty list
        [Fact]
        public async Task GetAllPersons_NoPersons_ToBeEmpty()
        {
            // Arrange
            _personsRepositoryMock.Setup(x => x.GetAllPersons()).ReturnsAsync(new List<Person>());

            // Act
            List<PersonResponse> persons = await _personsService.GetAllPersons();

            // Assert
            persons.Should().BeEmpty();
        }

        // First, we will add few persons; and then when we call GetAllPersons(), it should return all the added persons
        [Fact]
        public async Task GetAllPersons_WithPersons_ToBeSuccessful()
        {
            // Arrange
            List<Person> persons = CreateTestPersons();
            List<PersonResponse> personResponsesListExpected = persons.Select(p => p.ToPersonResponse()).ToList();

            // Print Expected
            _testOutputHelper.WriteLine("Expected:");
            foreach (var personResponse in personResponsesListExpected)
            {
                _testOutputHelper.WriteLine(personResponse.ToString());
            }

            _personsRepositoryMock.Setup(x => x.GetAllPersons()).ReturnsAsync(persons);

            // Act
            List<PersonResponse> personsListFromGet = await _personsService.GetAllPersons();

            // Print Actual
            _testOutputHelper.WriteLine("Actual:");
            foreach (var person in personsListFromGet)
            {
                _testOutputHelper.WriteLine(person.ToString());
            }

            // Assert
            personsListFromGet.Should().BeEquivalentTo(personResponsesListExpected);
        }

        #endregion

        #region GetFilteredPersons

        // When we supply searchString as null or empty, it should return all persons
        [Fact]
        public async Task GetFilterdPersons_EmptySearchText()
        {
            // Arrange
            List<Person> persons = CreateTestPersons();
            List<PersonResponse> personResponsesListExpected = persons.Select(p => p.ToPersonResponse()).ToList();

            _personsRepositoryMock.Setup(x => x.GetAllPersons()).ReturnsAsync(persons);

            // Print Expected
            _testOutputHelper.WriteLine("Expected:");
            foreach (var personResponse in personResponsesListExpected)
            {
                _testOutputHelper.WriteLine(personResponse.ToString());
            }

            // Act
            List<PersonResponse> personsFromGet = await _personsService.GetFilteredPersons(nameof(Person.PersonName), "");

            // Print Actual
            _testOutputHelper.WriteLine("Actual:");
            foreach (var person in personsFromGet)
            {
                _testOutputHelper.WriteLine(person.ToString());
            }

            // Assert
            personsFromGet.Should().HaveCount(3);
            personsFromGet.Should().BeEquivalentTo(personResponsesListExpected);
        }

        // First we will add few persons; and then we will search based on person name with some search string. It should return the matching persons
        [Fact]
        public async Task GetFilterdPersons_SearchByPersonName()
        {
            // Arrange
            List<Person> persons = CreateTestPersons();
            List<PersonResponse> allPersonResponses = persons.Select(p => p.ToPersonResponse()).ToList();

            _personsRepositoryMock.Setup(x => x.GetFilteredPersons(It.IsAny<Expression<Func<Person, bool>>>()))
                .ReturnsAsync((Expression<Func<Person, bool>> predicate) =>
                {
                    return persons.Where(predicate.Compile()).ToList();
                });

            // Print Expected
            _testOutputHelper.WriteLine("Before Search:");
            foreach (var personResponse in allPersonResponses)
            {
                _testOutputHelper.WriteLine(personResponse.ToString());
            }

            // Act
            List<PersonResponse> personsFromSearch = await _personsService.GetFilteredPersons(nameof(PersonResponse.PersonName), "m");

            // Print Actual
            _testOutputHelper.WriteLine("After Search:");
            foreach (var person in personsFromSearch)
            {
                _testOutputHelper.WriteLine(person.ToString());
            }

            // Assert
            personsFromSearch.Should().OnlyContain(p =>
                p.PersonName != null &&
                p.PersonName.Contains("m", StringComparison.OrdinalIgnoreCase));

            var expectedPersons = allPersonResponses.Where(p =>
                p.PersonName != null &&
                p.PersonName.Contains("m", StringComparison.OrdinalIgnoreCase)).ToList();

            personsFromSearch.Should().BeEquivalentTo(expectedPersons);
        }

        #endregion

        #region GetSortedPersons

        // When we sort based on PersonName in DESC, it should return all persons sorted in descending order of PersonName
        [Fact]
        public async Task GetSortedPersons_ToBeSuccessful()
        {
            // Arrange
            List<Person> persons = CreateTestPersons();
            List<PersonResponse> personResponsesFromAdd = persons.Select(p => p.ToPersonResponse()).ToList();

            _personsRepositoryMock.Setup(x => x.GetAllPersons()).ReturnsAsync(persons);

            // Print Expected
            _testOutputHelper.WriteLine("Before Sort:");
            foreach (var personResponse in personResponsesFromAdd)
            {
                _testOutputHelper.WriteLine(personResponse.ToString());
            }

            // Act
            List<PersonResponse> allPersons = await _personsService.GetAllPersons();
            List<PersonResponse> personsListFromSort = await _personsService.GetSortedPersons(allPersons, nameof(PersonResponse.PersonName), SortOrderOptions.ASC);

            // Print Actual
            _testOutputHelper.WriteLine("After Sort:");
            foreach (var person in personsListFromSort)
            {
                _testOutputHelper.WriteLine(person.ToString());
            }

            // Assert
            personsListFromSort.Should().BeInAscendingOrder(x => x.PersonName);
        }


        #endregion

        #region UpdatePerson

        // When we supply null as PersonUpdateRequest, it should throw ArgumentNullException
        [Fact]
        public async Task UpdatePerson_NullPersonUpdateRequest()
        {
            // Arrange
            PersonUpdateRequest? personUpdateRequest = null;

            // Act
            Func<Task> action = async () => await _personsService.UpdatePerson(personUpdateRequest!);

            // Assert
            await action.Should().ThrowAsync<ArgumentNullException>();
        }

        // When we supply invalid person id as PersonUpdateRequest, it should throw ArgumentException
        [Fact]
        public async Task UpdatePerson_InvalidPersonID_ToBeArgumentException()
        {
            // Arrange
            PersonUpdateRequest? personUpdateRequest = _fixture.Create<PersonUpdateRequest>();

            _personsRepositoryMock.Setup(x => x.GetPersonByID(It.IsAny<Guid>())).ReturnsAsync(null as Person);

            // Act
            Func<Task> action = async () => await _personsService.UpdatePerson(personUpdateRequest!);

            // Assert
            await action.Should().ThrowAsync<ArgumentException>();
        }

        // When PersonName is null, it should throw ArgumentException
        [Fact]
        public async Task UpdatePerson_PersonNameIsNull_ToBeArgumentException()
        {
            // Arrange
            Person person = _fixture.Create<Person>();
            PersonResponse personResponse = person.ToPersonResponse();

            PersonUpdateRequest? personUpdateRequest = personResponse.ToPersonUpdateRequest();
            personUpdateRequest.PersonName = null;

            // Act
            Func<Task> action = async () => await _personsService.UpdatePerson(personUpdateRequest);

            // Assert
            await action.Should().ThrowAsync<ArgumentException>();
        }

        // First, add a new person and try to update the person name and email
        [Fact]
        public async Task UpdatePerson_PersonFullDetailsUpdate_ToBeSuccessful()
        {
            // Arrange
            Person person = _fixture.Create<Person>();
            PersonResponse personResponseExpected = person.ToPersonResponse();

            PersonUpdateRequest? personUpdateRequest = personResponseExpected.ToPersonUpdateRequest();
            personUpdateRequest.PersonName = "Updated Name";
            personUpdateRequest.Email = "Updated@gmail.com";

            Person updatedPerson = personUpdateRequest.ToPerson();

            _personsRepositoryMock.Setup(x => x.GetPersonByID(It.IsAny<Guid>())).ReturnsAsync(person);
            _personsRepositoryMock.Setup(x => x.UpdatePerson(It.IsAny<Person>())).ReturnsAsync(updatedPerson);

            // Act 
            PersonResponse personResponseFromUpdate = await _personsService.UpdatePerson(personUpdateRequest);

            // Assert
            personResponseFromUpdate.PersonName.Should().Be("Updated Name");
            personResponseFromUpdate.Email.Should().Be("Updated@gmail.com");
            personResponseFromUpdate.PersonID.Should().Be(person.PersonID);
        }


        #endregion

        #region DeletePerson

        // If you supply an invalid PersonID, it should return false
        [Fact]
        public async Task DeletePerson_InvalidPersonId_ToBeFalse()
        {
            // Arrange
            Guid personId = Guid.NewGuid();

            _personsRepositoryMock.Setup(x => x.GetPersonByID(It.IsAny<Guid>())).ReturnsAsync(null as Person);

            // Act
            bool deleteResult = await _personsService.DeletePerson(personId);

            // Assert
            deleteResult.Should().BeFalse();
        }

        // if you supply a valid PersonID, it should delete the person and return true
        [Fact]
        public async Task DeletePerson_ValidPersonId_ToBeSuccessful()
        {
            // Arrange
            Person person = _fixture.Create<Person>();

            _personsRepositoryMock.Setup(x => x.GetPersonByID(It.IsAny<Guid>())).ReturnsAsync(person);
            _personsRepositoryMock.Setup(x => x.DeletePersonByID(It.IsAny<Guid>())).ReturnsAsync(true);

            // Act
            bool deleteResult = await _personsService.DeletePerson(person.PersonID);

            // Assert
            deleteResult.Should().BeTrue();
        }

        // if you supply a null personId
        [Fact]
        public async Task DeletePerson_NullPersonId_ToThrowArgumentNullException()
        {
            // Arrange
            Guid? personId = null;

            // Act
            Func<Task> action = async () => await _personsService.DeletePerson(personId);

            // Assert
            await action.Should().ThrowAsync<ArgumentNullException>();
        }

        #endregion
    }
}