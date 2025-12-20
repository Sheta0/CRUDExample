using Entities;
using Microsoft.Extensions.Logging;
using RepositoryContracts;
using Serilog;
using SerilogTimings;
using ServiceContracts.Contracts;
using ServiceContracts.DTOs;
using ServiceContracts.Enums;
using Services.Helpers;
using System.Linq.Expressions;

namespace Services
{
    public class PersonsService(IPersonsRepository personsRepository, ILogger<PersonsService> logger, IDiagnosticContext diagnosticContext) : IPersonsService
    {
        public async Task<PersonResponse> AddPerson(PersonAddRequest? personAddRequest)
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

            // generate new PersonID
            person.PersonID = Guid.NewGuid();

            // add Person using repository
            await personsRepository.AddPerson(person);

            // convert Person to PersonResponse
            return person.ToPersonResponse();
        }

        public async Task<List<PersonResponse>> GetAllPersons()
        {
            logger.LogInformation("GetAllPersons method of PersonsService called.");

            var persons = await personsRepository.GetAllPersons();

            return persons.Select(person => person.ToPersonResponse()).ToList();
        }

        public async Task<PersonResponse?> GetPersonById(Guid? personId)
        {
            if (personId == null)
                return null;

            Person? person = await personsRepository.GetPersonByID(personId.Value);

            if (person is null)
                return null;

            return person.ToPersonResponse();
        }

        public async Task<List<PersonResponse>> GetFilteredPersons(string searchBy, string? searchString)
        {
            logger.LogInformation("GetFilteredPersons method of PersonsService called.");

            List<Person> persons;

            using (Operation.Time("Filtering persons from database"))
            {

                // check if "searchBy" or "searchString" is null
                if (string.IsNullOrEmpty(searchBy) || string.IsNullOrEmpty(searchString))
                {
                    persons = await personsRepository.GetAllPersons();
                }
                else
                {
                    Expression<Func<Person, bool>> predicate = searchBy switch
                    {
                        nameof(PersonResponse.PersonName) => person => person.PersonName != null &&
                                                                        person.PersonName.Contains(searchString),

                        nameof(PersonResponse.Email) => person => person.Email != null &&
                                                                  person.Email.Contains(searchString),

                        nameof(PersonResponse.DateOfBirth) => person => person.DateOfBirth != null &&
                                                                         person.DateOfBirth.Value.ToString("dd-MMMM-yyyy")
                                                                         .Contains(searchString),

                        nameof(PersonResponse.Gender) => person => person.Gender != null &&
                                                                   person.Gender.StartsWith(searchString),

                        nameof(PersonResponse.CountryID) => person => person.Country != null &&
                                                                    person.Country.CountryName != null &&
                                                                    person.Country.CountryName.Contains(searchString),

                        nameof(PersonResponse.Address) => person => person.Address != null &&
                                                                    person.Address.Contains(searchString),

                        _ => person => true
                    };

                    persons = await personsRepository.GetFilteredPersons(predicate);
                }
            }

            diagnosticContext.Set("Persons", persons);

            return persons.Select(person => person.ToPersonResponse()).ToList();
        }

        public async Task<List<PersonResponse>> GetSortedPersons(List<PersonResponse> allPersons, string sortBy, SortOrderOptions sortOrder)
        {
            logger.LogInformation("GetSortedPersons method of PersonsService called.");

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

                nameof(PersonResponse.ReceiveNewsLetters) => sortOrder == SortOrderOptions.ASC ?
                                                               allPersons.OrderBy(person => person.ReceiveNewsLetters).ToList() :
                                                               allPersons.OrderByDescending(person => person.ReceiveNewsLetters).ToList(),

                nameof(PersonResponse.Country) => sortOrder == SortOrderOptions.ASC ?
                                                   allPersons.OrderBy(person => person.Country, StringComparer.OrdinalIgnoreCase).ToList() :
                                                   allPersons.OrderByDescending(person => person.Country, StringComparer.OrdinalIgnoreCase).ToList(),
                _ => allPersons
            };

            return sortedPersons;
        }

        public async Task<PersonResponse> UpdatePerson(PersonUpdateRequest? personUpdateRequest)
        {
            // check if personUpdateRequest is null
            if (personUpdateRequest == null)
            {
                throw new ArgumentNullException(nameof(personUpdateRequest), "Person update request cannot be null.");
            }
            // Model Validation
            ValidationHelper.ModelValidation(personUpdateRequest);

            // find the person to update using repository
            Person? matchingPerson = await personsRepository.GetPersonByID(personUpdateRequest.PersonID);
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
            matchingPerson.CountryID = personUpdateRequest.CountryID;
            matchingPerson.ReceiveNewsLetters = personUpdateRequest.ReceiveNewsLetters;

            await personsRepository.UpdatePerson(matchingPerson);

            return matchingPerson.ToPersonResponse();
        }

        public async Task<bool> DeletePerson(Guid? personId)
        {
            if (personId == null)
                throw new ArgumentNullException(nameof(personId), "Person ID cannot be null.");

            Person? personToDelete = await personsRepository.GetPersonByID(personId.Value);
            if (personToDelete == null)
                return false;

            return await personsRepository.DeletePersonByID(personId.Value);
        }
    }
}