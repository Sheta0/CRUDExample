using Entities;
using ServiceContracts.Contracts;
using ServiceContracts.DTOs;
using ServiceContracts.Enums;
using Services;
using Xunit.Abstractions;

namespace CRUDTests
{
    public class PersonsServiceTest
    {
        private readonly IPersonsService _personsService;
        private readonly ICountriesService _countryService;
        private readonly ITestOutputHelper _testOutputHelper;
        public PersonsServiceTest(ITestOutputHelper testOutputHelper)
        {
            _countryService = new CountriesService(false);
            _personsService = new PersonsService(_countryService, false);
            _testOutputHelper = testOutputHelper;
        }

        private List<PersonResponse> AddPeopleWithCountries()
        {
            // Arrange
            CountryAddRequest countryAddRequest1 = new CountryAddRequest()
            {
                CountryName = "USA"
            };
            CountryAddRequest countryAddRequest2 = new CountryAddRequest()
            {
                CountryName = "Canada"
            };

            CountryResponse countryResponse1 = _countryService.AddCountry(countryAddRequest1);
            CountryResponse countryResponse2 = _countryService.AddCountry(countryAddRequest2);

            PersonAddRequest personAddRequest1 = new PersonAddRequest()
            {
                PersonName = "John Smith",
                Email = "john@example.com",
                DateOfBirth = new DateTime(1990, 1, 1),
                Address = "123 Main St",
                CountryId = countryResponse1.CountryID,
                Gender = GenderOptions.Male,
                RecieveNewsLetters = true
            };

            PersonAddRequest personAddRequest2 = new PersonAddRequest()
            {
                PersonName = "Jane Doe",
                Email = "jane@example.com",
                DateOfBirth = new DateTime(1992, 5, 15),
                Address = "456 Oak Ave",
                CountryId = countryResponse2.CountryID,
                Gender = GenderOptions.Female,
                RecieveNewsLetters = false
            };

            PersonAddRequest personAddRequest3 = new PersonAddRequest()
            {
                PersonName = "Bob Johnson",
                Email = "bob@example.com",
                DateOfBirth = new DateTime(1988, 8, 20),
                Address = "789 Elm St",
                CountryId = countryResponse1.CountryID,
                Gender = GenderOptions.Male,
                RecieveNewsLetters = true
            };

            // Act

            List<PersonAddRequest> personAddRequests = new List<PersonAddRequest>()
            {
                personAddRequest1, personAddRequest2, personAddRequest3
            };

            List<PersonResponse> personResponses = new List<PersonResponse>();

            foreach (var personAddRequest in personAddRequests)
            {
                personResponses.Add(_personsService.AddPerson(personAddRequest));
            }

            return personResponses;
        }

        #region AddPerson

        // When we supply null value as PersonAddRequest, then it should throw ArgumentNullException
        [Fact]
        public void AddPerson_NullPerson()
        {
            // Arrange
            PersonAddRequest? personAddRequest = null;
            // Act & Assert
            Assert.Throws<ArgumentNullException>(() => _personsService.AddPerson(personAddRequest!));
        }

        // When we supply null value as PersonName, then it should throw ArgumentException
        [Fact]
        public void AddPerson_NullPersonName()
        {
            // Arrange
            PersonAddRequest? personAddRequest = new PersonAddRequest() { PersonName = null };
            // Act & Assert
            Assert.Throws<ArgumentException>(() => _personsService.AddPerson(personAddRequest!));
        }

        // When we supply proper person details, then it should add the person into the person list and return PersonResponse object with a newly generated PersonID
        [Fact]
        public void AddPerson_ProperPersonDetails()
        {
            // Arrange
            PersonAddRequest? personAddRequest = new PersonAddRequest()
            {
                PersonName = "John Doe",
                Email = "John@example.com",
                DateOfBirth = new DateTime(1990, 1, 1),
                Address = "123 Main St",
                CountryId = Guid.NewGuid(),
                Gender = GenderOptions.Male,
                RecieveNewsLetters = true
            };

            // Act 
            PersonResponse? personResponseFromAdd = _personsService.AddPerson(personAddRequest);

            // Assert
            Assert.True(personResponseFromAdd.PersonId != Guid.Empty);
            Assert.Contains(personResponseFromAdd, _personsService.GetAllPersons());
        }

        [Fact]
        public void AddPerson_AgeLessThan18()
        {
            // Arrange
            PersonAddRequest? personAddRequest = new PersonAddRequest()
            {
                PersonName = "Jane Doe",
                Email = "Jane@example.com",
                DateOfBirth = DateTime.Now.AddYears(-17), // 17 years old
                Address = "456 Main St",
                CountryId = Guid.NewGuid(),
                Gender = GenderOptions.Female,
                RecieveNewsLetters = false
            };

            // Act & Assert
            Assert.Throws<ArgumentException>(() => _personsService.AddPerson(personAddRequest));
        }

        #endregion

        #region GetPersonById

        // When we supply null value as personId, then it should return null
        [Fact]
        public void GetPersonById_NullPersonId()
        {
            // Arrange
            Guid? personId = null;

            // Act
            PersonResponse? personResponse = _personsService.GetPersonById(personId);

            // Assert
            Assert.Null(personResponse);
        }

        // When we supply a valid personId, it should return the corresponding PersonResponse object
        [Fact]
        public void GetPersonById_ValidPersonId()
        {

            // Arrange
            CountryAddRequest? countryAddRequest = new CountryAddRequest()
            {
                CountryName = "TestCountry"
            };

            var countryResponse = _countryService.AddCountry(countryAddRequest);

            PersonAddRequest? personAddRequest = new PersonAddRequest()
            {
                PersonName = "Alice Smith",
                Email = "Alice@gmail.com",
                Address = "789 Main St",
                Gender = GenderOptions.Female,
                CountryId = countryResponse.CountryID,
                DateOfBirth = new DateTime(1995, 5, 15),
                RecieveNewsLetters = true
            };

            // Act
            PersonResponse personResponseFromAdd = _personsService.AddPerson(personAddRequest);
            PersonResponse? personResponseFromGet = _personsService.GetPersonById(personResponseFromAdd.PersonId)!;

            // Arrange
            Assert.Equal(personResponseFromAdd, personResponseFromGet);
        }

        #endregion

        #region GetAllPersons

        // When there are no persons in the system, GetAllPersons should return an empty list
        [Fact]
        public void GetAllPersons_NoPersons()
        {
            // Arrange

            // Act
            List<PersonResponse> persons = _personsService.GetAllPersons();

            // Assert
            Assert.Empty(persons);
        }

        // First, we will add few persons; and then when we call GetAllPersons(), it should return all the added persons
        [Fact]
        public void GetAllPersons_WithPersons()
        {
            // Arrange
            var personResponses = AddPeopleWithCountries();

            // Print Expected
            _testOutputHelper.WriteLine("Expected:");
            foreach (var personResponse in personResponses)
            {
                _testOutputHelper.WriteLine(personResponse.ToString());
            }

            List<PersonResponse> persons = _personsService.GetAllPersons();

            // Print Actual
            _testOutputHelper.WriteLine("Actual:");
            foreach (var person in persons)
            {
                _testOutputHelper.WriteLine(person.ToString());
            }

            // Assert
            Assert.Equal(3, persons.Count);

            foreach (PersonResponse personResponse in personResponses)
            {
                Assert.Contains(personResponse, persons);
            }
        }

        #endregion

        #region GetFilteredPersons

        // When we supply searchString as null or empty, it should return all persons
        [Fact]
        public void GetFilterdPersons_EmptySearchText()
        {
            // Arrange
            var personResponses = AddPeopleWithCountries();

            // Print Expected
            _testOutputHelper.WriteLine("Expected:");
            foreach (var personResponse in personResponses)
            {
                _testOutputHelper.WriteLine(personResponse.ToString());
            }

            List<PersonResponse> persons = _personsService.GetFilteredPersons(nameof(Person.PersonName), "");

            // Print Actual
            _testOutputHelper.WriteLine("Actual:");
            foreach (var person in persons)
            {
                _testOutputHelper.WriteLine(person.ToString());
            }

            // Assert
            Assert.Equal(3, persons.Count);

            foreach (PersonResponse personResponse in personResponses)
            {
                Assert.Contains(personResponse, persons);
            }
        }

        // First we will add few persons; and then we will search based on person name with some search string. It should return the matching persons
        [Fact]
        public void GetFilterdPersons_SearchByPersonName()
        {
            // Arrange
            var personResponses = AddPeopleWithCountries();

            // Print Expected
            _testOutputHelper.WriteLine("Expected:");
            foreach (var personResponse in personResponses)
            {
                _testOutputHelper.WriteLine(personResponse.ToString());
            }

            List<PersonResponse> persons = _personsService.GetFilteredPersons(nameof(PersonResponse.PersonName), "jo");

            // Print Actual
            _testOutputHelper.WriteLine("Actual:");
            foreach (var person in persons)
            {
                _testOutputHelper.WriteLine(person.ToString());
            }

            // Assert

            foreach (PersonResponse personResponse in personResponses)
            {
                if (personResponse.PersonName != null)
                    if (personResponse.PersonName.Contains("jo", StringComparison.OrdinalIgnoreCase))
                        Assert.Contains(personResponse, persons);
            }
        }

        #endregion

        #region GetSortedPersons

        // When we sort based on PersonName in DESC, it should return all persons sorted in descending order of PersonName
        [Fact]
        public void GetSortedPersons()
        {
            // Arrange
            var personResponsesFromAdd = AddPeopleWithCountries();

            // Print Expected
            _testOutputHelper.WriteLine("Expected:");
            foreach (var personResponse in personResponsesFromAdd)
            {
                _testOutputHelper.WriteLine(personResponse.ToString());
            }

            List<PersonResponse> allPersons = _personsService.GetAllPersons();

            // Act
            List<PersonResponse> personsListFromSort = _personsService.GetSortedPersons(allPersons, nameof(PersonResponse.PersonName), SortOrderOptions.ASC);

            // Print Actual
            _testOutputHelper.WriteLine("Actual:");
            foreach (var person in personsListFromSort)
            {
                _testOutputHelper.WriteLine(person.ToString());
            }
            personResponsesFromAdd = personResponsesFromAdd.OrderBy(temp => temp.PersonName).ToList();

            // Assert

            for (int i = 0; i < personResponsesFromAdd.Count; i++)
            {
                Assert.Equal(personResponsesFromAdd[i], personsListFromSort[i]);
            }
        }


        #endregion

        #region UpdatePerson

        // When we supply null as PersonUpdateRequest, it should throw ArgumentNullException
        [Fact]
        public void UpdatePerson_NullPersonUpdateRequest()
        {
            // Arrange
            PersonUpdateRequest? personUpdateRequest = null;
            // Act & Assert
            Assert.Throws<ArgumentNullException>(() => _personsService.UpdatePerson(personUpdateRequest!));
        }

        // When we supply invalid person id as PersonUpdateRequest, it should throw ArgumentNullException
        [Fact]
        public void UpdatePerson_InvalidPersonID()
        {
            // Arrange
            PersonUpdateRequest? personUpdateRequest = new PersonUpdateRequest() { PersonID = Guid.NewGuid() };
            // Act & Assert
            Assert.Throws<ArgumentException>(() => _personsService.UpdatePerson(personUpdateRequest!));
        }

        // When PersonName is null, it should throw ArgumentException
        [Fact]
        public void UpdatePerson_PersonNameIsNull()
        {
            // Arrange
            var personResponses = AddPeopleWithCountries();

            PersonUpdateRequest? personUpdateRequest = personResponses[0].ToPersonUpdateRequest();
            personUpdateRequest.PersonName = null;

            // Act & Assert
            Assert.Throws<ArgumentException>(() => _personsService.UpdatePerson(personUpdateRequest));
        }

        // First, add a new person and try to update the person name and email
        [Fact]
        public void UpdatePerson_PersonFullDetailsUpdate()
        {
            // Arrange
            var personResponses = AddPeopleWithCountries();

            PersonUpdateRequest? personUpdateRequest = personResponses[0].ToPersonUpdateRequest();

            personUpdateRequest.PersonName = "Updated Name";
            personUpdateRequest.Email = "Updated@gmail.com";

            // Act 
            PersonResponse peronResponseFromUpdate = _personsService.UpdatePerson(personUpdateRequest);

            PersonResponse peronResponseFromGet = _personsService.GetPersonById(personResponses[0].PersonId)!;

            // Assert
            Assert.Equal(peronResponseFromGet, peronResponseFromUpdate);
        }


        #endregion

        #region DeletePerson

        // If you supply an invalid PersonID, it should return false
        [Fact]
        public void DeletePerson_InvalidPersonId()
        {
            // Arrange
            Guid personId = Guid.NewGuid();
            // Act
            bool deleteResult = _personsService.DeletePerson(personId);
            // Assert
            Assert.False(deleteResult);
        }

        // if you supply a valid PersonID, it should delete the person and return true
        [Fact]
        public void DeletePerson_ValidPersonId()
        {
            // Arrange
            var personResponses = AddPeopleWithCountries();
            Guid personId = personResponses[0].PersonId;
            // Act
            bool deleteResult = _personsService.DeletePerson(personId);
            PersonResponse? personResponseFromGet = _personsService.GetPersonById(personId);
            // Assert
            Assert.True(deleteResult);
            Assert.Null(personResponseFromGet);
        }

        // if you supply a null personId
        [Fact]
        public void DeletePerson_NullPersonId()
        {
            // Arrange
            Guid? personId = null;
            // Act & Assert
            Assert.Throws<ArgumentNullException>(() => _personsService.DeletePerson(personId));


            #endregion
        }
    }
}