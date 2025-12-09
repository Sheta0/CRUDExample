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

        public PersonsService(ICountriesService countriesService, bool initialize = true)
        {
            _persons = new List<Person>();
            _countriesService = countriesService;

            if (initialize)
            {
                _persons.AddRange(new List<Person>()
                {
                    new Person() { PersonId = Guid.Parse("0b941f70-5e01-4fda-bc28-5d833cdd0731"), PersonName = "John Smith", Email = "john.smith@example.com", DateOfBirth = DateTime.Parse("1985-03-15"), Gender = "Male", CountryId = Guid.Parse("85f4be36-720e-4f1d-9a1d-52604acc38b8"), Address = "123 Main St, New York", RecieveNewsLetters = true },
                    new Person() { PersonId = Guid.Parse("ff0921ac-2dea-4181-8f08-c0f0cdda1412"), PersonName = "Emma Johnson", Email = "emma.johnson@example.com", DateOfBirth = DateTime.Parse("1990-07-22"), Gender = "Female", CountryId = Guid.Parse("9d2bb54b-a0fc-405b-8880-e65fbc64a583"), Address = "456 Oxford Street, London", RecieveNewsLetters = false },
                    new Person() { PersonId = Guid.Parse("ae9696fb-9516-4826-ab77-66794199c719"), PersonName = "Yuki Tanaka", Email = "yuki.tanaka@example.com", DateOfBirth = DateTime.Parse("1988-11-10"), Gender = "Female", CountryId = Guid.Parse("f078bc7b-8043-4053-bf0d-8f3b8239c1c7"), Address = "789 Shibuya, Tokyo", RecieveNewsLetters = true },
                    new Person() { PersonId = Guid.Parse("31bd9468-568d-4b7d-ab6f-3ac86baadceb"), PersonName = "Michael Brown", Email = "michael.brown@example.com", DateOfBirth = DateTime.Parse("1992-05-08"), Gender = "Male", CountryId = Guid.Parse("85f4be36-720e-4f1d-9a1d-52604acc38b8"), Address = "321 Park Ave, Los Angeles", RecieveNewsLetters = true },
                    new Person() { PersonId = Guid.Parse("096845a7-daa9-41a0-adaf-e802ae8ecfe6"), PersonName = "Ji-woo Kim", Email = "jiwoo.kim@example.com", DateOfBirth = DateTime.Parse("1995-02-14"), Gender = "Female", CountryId = Guid.Parse("c5f8328d-fbea-441f-be06-f7f86e89eb45"), Address = "555 Gangnam-gu, Seoul", RecieveNewsLetters = false },
                    new Person() { PersonId = Guid.Parse("88c4108c-b0f5-40a0-b772-d26de8ddb50c"), PersonName = "Ahmed Hassan", Email = "ahmed.hassan@example.com", DateOfBirth = DateTime.Parse("1987-09-30"), Gender = "Male", CountryId = Guid.Parse("0da1df54-bae5-4663-91e1-e396e43516a8"), Address = "777 Nile Street, Cairo", RecieveNewsLetters = true },
                    new Person() { PersonId = Guid.Parse("d186ef0e-cb14-4d8b-965e-1aa62003c732"), PersonName = "Sophie Williams", Email = "sophie.williams@example.com", DateOfBirth = DateTime.Parse("1993-12-25"), Gender = "Female", CountryId = Guid.Parse("9d2bb54b-a0fc-405b-8880-e65fbc64a583"), Address = "888 Baker Street, Manchester", RecieveNewsLetters = true },
                    new Person() { PersonId = Guid.Parse("b05db680-eb67-4adb-a95b-37e72a1f317f"), PersonName = "Hiroshi Yamamoto", Email = "hiroshi.yamamoto@example.com", DateOfBirth = DateTime.Parse("1982-06-18"), Gender = "Male", CountryId = Guid.Parse("f078bc7b-8043-4053-bf0d-8f3b8239c1c7"), Address = "999 Osaka Boulevard, Osaka", RecieveNewsLetters = false },
                    new Person() { PersonId = Guid.Parse("a0e2d361-6600-4c35-adc5-273f0035e587"), PersonName = "Sarah Davis", Email = "sarah.davis@example.com", DateOfBirth = DateTime.Parse("1991-04-05"), Gender = "Female", CountryId = Guid.Parse("85f4be36-720e-4f1d-9a1d-52604acc38b8"), Address = "111 Washington Ave, Chicago", RecieveNewsLetters = true },
                    new Person() { PersonId = Guid.Parse("7804d8a3-a475-4ee4-9326-9a287d0413e5"), PersonName = "Min-jun Park", Email = "minjun.park@example.com", DateOfBirth = DateTime.Parse("1989-08-12"), Gender = "Male", CountryId = Guid.Parse("c5f8328d-fbea-441f-be06-f7f86e89eb45"), Address = "222 Busan Street, Busan", RecieveNewsLetters = false }
                });
            }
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