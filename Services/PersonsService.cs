using Entities;
using ServiceContracts.Contracts;
using ServiceContracts.DTOs;
using ServiceContracts.Enums;
using Services.Helpers;

namespace Services
{
    public class PersonsService : IPersonsService
    {
        private readonly List<Person> _persons;
        private readonly ICountriesService _countriesService;
        public PersonsService()
        {
            _persons = new List<Person>();
            _countriesService = new CountriesService();
        }

        /// <summary>
        /// Converts a <see cref="Person"/> instance to a <see cref="PersonResponse"/>, including country name
        /// information.
        /// </summary>
        /// <remarks>If the person's country ID does not correspond to a known country, the country name
        /// in the response will be null.</remarks>
        /// <param name="person">The <see cref="Person"/> object to convert. Cannot be null.</param>
        /// <returns>A <see cref="PersonResponse"/> representing the provided person, with the country name populated if
        /// available.</returns>
        private PersonResponse ConvertPersonToPersonResponse(Person person)
        {
            PersonResponse personResponse = person.ToPersonResponse();
            personResponse.Country = _countriesService.GetCountryById(person.CountryId)?.CountryName;

            return personResponse;
        }

        public PersonResponse AddPerson(PersonAddRequest? personAddRequest)
        {
            // check if personAddRequest is null
            if (personAddRequest == null)
            {
                throw new ArgumentNullException(nameof(personAddRequest), "Person add request cannot be null.");
            }

            // Model Validation
            ValidationHelper.ModelValidation(personAddRequest);

            // convert personAddRequest to Person
            Person person = personAddRequest.ToPerson();

            // generate new PersonId
            person.PersonId = Guid.NewGuid();

            // add Person to _persons list
            _persons.Add(person);

            // convert Person to PersonResponse
            PersonResponse personResponse = ConvertPersonToPersonResponse(person);

            return personResponse;
        }
        public List<PersonResponse> GetAllPersons()
        {
            return _persons.Select(person => ConvertPersonToPersonResponse(person)).ToList();
        }

        public PersonResponse? GetPersonById(Guid? personId)
        {
            if (personId == null)
                return null;

            Person? person = _persons.FirstOrDefault(p => p.PersonId == personId);

            if (person is null)
                return null;

            PersonResponse personResponse = ConvertPersonToPersonResponse(person);

            return personResponse;
        }

        public List<PersonResponse> GetFilteredPersons(string searchBy, string? searchString)
        {
            List<PersonResponse> allPersons = GetAllPersons();

            // check if "searchBy" or "searchString" is null
            if (string.IsNullOrEmpty(searchBy) || string.IsNullOrEmpty(searchString))
            {
                return allPersons;
            }

            List<PersonResponse> filteredPersons = searchBy switch
            {
                nameof(PersonResponse.PersonName) => allPersons.Where(person => (!string.IsNullOrEmpty(person.PersonName)) &&
                                                                    person.PersonName.Contains(searchString, StringComparison.OrdinalIgnoreCase))
                                                                    .ToList(),

                nameof(PersonResponse.Email) => allPersons.Where(person => (!string.IsNullOrEmpty(person.Email)) &&
                                                                    person.Email.Contains(searchString, StringComparison.OrdinalIgnoreCase))
                                                                    .ToList(),

                nameof(PersonResponse.DateOfBirth) => allPersons.Where(person => person.DateOfBirth != null &&
                                                                             person.DateOfBirth.Value.ToString("dd-MMMM-yyyy")
                                                                             .Contains(searchString, StringComparison.OrdinalIgnoreCase))
                                                                             .ToList(),

                nameof(PersonResponse.Gender) => allPersons.Where(person => (!string.IsNullOrEmpty(person.Gender)) &&
                                                                         person.Gender.StartsWith(searchString, StringComparison.OrdinalIgnoreCase))
                                                                         .ToList(),

                nameof(PersonResponse.Country) => allPersons.Where(person => (!string.IsNullOrEmpty(person.Country)) &&
                                                                            person.Country.Contains(searchString, StringComparison.OrdinalIgnoreCase))
                                                                            .ToList(),

                nameof(PersonResponse.Address) => allPersons.Where(person => (!string.IsNullOrEmpty(person.Address)) &&
                                                                          person.Address.Contains(searchString, StringComparison.OrdinalIgnoreCase))
                                                                          .ToList(),
                nameof(PersonResponse.Age) => allPersons.Where(person => person.Age != null &&
                                                                      person.Age.Value.ToString().Contains(searchString, StringComparison.OrdinalIgnoreCase))
                                                                      .ToList(),
                _ => allPersons
            };

            return filteredPersons;
        }

        public List<PersonResponse> GetSortedPersons(List<PersonResponse> allPersons, string sortBy, SortOrderOptions sortOrder)
        {
            if (string.IsNullOrEmpty(sortBy))
                return allPersons;

            var sortedPersons = sortBy switch
            {
                nameof(PersonResponse.PersonName) => sortOrder == SortOrderOptions.ASC ?
                                                    allPersons.OrderBy(person => person.PersonName, StringComparer.OrdinalIgnoreCase).ToList() :
                                                    allPersons.OrderByDescending(person => person.PersonName, StringComparer.OrdinalIgnoreCase).ToList(),

                nameof(PersonResponse.Email) => sortOrder == SortOrderOptions.ASC ?
                                                allPersons.OrderBy(person => person.Email, StringComparer.OrdinalIgnoreCase).ToList() :
                                                allPersons.OrderByDescending(person => person.Email, StringComparer.OrdinalIgnoreCase).ToList(),

                nameof(PersonResponse.DateOfBirth) => sortOrder == SortOrderOptions.ASC ?
                                                     allPersons.OrderBy(person => person.DateOfBirth).ToList() :
                                                     allPersons.OrderByDescending(person => person.DateOfBirth).ToList(),

                nameof(PersonResponse.Age) => sortOrder == SortOrderOptions.ASC ?
                                                      allPersons.OrderBy(person => person.Age).ToList() :
                                                      allPersons.OrderByDescending(person => person.Age).ToList(),

                nameof(PersonResponse.Gender) => sortOrder == SortOrderOptions.ASC ?
                                                  allPersons.OrderBy(person => person.Gender).ToList() :
                                                  allPersons.OrderByDescending(person => person.Gender).ToList(),

                nameof(PersonResponse.Address) => sortOrder == SortOrderOptions.ASC ?
                                                   allPersons.OrderBy(person => person.Address, StringComparer.OrdinalIgnoreCase).ToList() :
                                                   allPersons.OrderByDescending(person => person.Address, StringComparer.OrdinalIgnoreCase).ToList(),

                nameof(PersonResponse.RecieveNewsLetters) => sortOrder == SortOrderOptions.ASC ?
                                                               allPersons.OrderBy(person => person.RecieveNewsLetters).ToList() :
                                                               allPersons.OrderByDescending(person => person.RecieveNewsLetters).ToList(),

                nameof(PersonResponse.Country) => sortOrder == SortOrderOptions.ASC ?
                                                   allPersons.OrderBy(person => person.Country, StringComparer.OrdinalIgnoreCase).ToList() :
                                                   allPersons.OrderByDescending(person => person.Country, StringComparer.OrdinalIgnoreCase).ToList(),
                _ => allPersons
            };

            return sortedPersons;
        }

        public PersonResponse UpdatePerson(PersonUpdateRequest? personUpdateRequest)
        {
            // check if personUpdateRequest is null
            if (personUpdateRequest == null)
            {
                throw new ArgumentNullException(nameof(personUpdateRequest), "Person update request cannot be null.");
            }
            // Model Validation
            ValidationHelper.ModelValidation(personUpdateRequest);
            // find the person to update in the _persons list
            Person? matchingPerson = _persons.FirstOrDefault(p => p.PersonId == personUpdateRequest.PersonID);
            if (matchingPerson == null)
            {
                throw new ArgumentException($"Person with ID {personUpdateRequest.PersonID} not found.", nameof(personUpdateRequest.PersonID));
            }

            // update person details
            matchingPerson.PersonName = personUpdateRequest.PersonName;
            matchingPerson.Email = personUpdateRequest.Email;
            matchingPerson.DateOfBirth = personUpdateRequest.DateOfBirth;
            matchingPerson.Gender = personUpdateRequest.Gender.ToString();
            matchingPerson.Address = personUpdateRequest.Address;
            matchingPerson.CountryId = personUpdateRequest.CountryId;
            matchingPerson.RecieveNewsLetters = personUpdateRequest.RecieveNewsLetters;

            return ConvertPersonToPersonResponse(matchingPerson);
        }

        public bool DeletePerson(Guid? personId)
        {
            if (personId == null)
                throw new ArgumentNullException(nameof(personId), "Person ID cannot be null.");
            Person? personToDelete = _persons.FirstOrDefault(p => p.PersonId == personId);
            if (personToDelete == null)
                return false;
            _persons.Remove(personToDelete);
            return true;
        }
    }
}