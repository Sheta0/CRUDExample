using Entities;
using ServiceContracts.Enums;

namespace ServiceContracts.DTOs
{
    /// <summary>
    /// Represents the response data for a person, including identification, contact information, demographic details,
    /// and subscription preferences.
    /// </summary>
    /// <remarks>This class is typically used to transfer person-related data between application layers or in
    /// API responses. All properties are optional except for the person identifier. The class provides value-based
    /// equality comparison by overriding <see cref="Equals(object)"/>.</remarks>
    public class PersonResponse
    {
        public Guid PersonID { get; set; }
        public string? PersonName { get; set; }
        public string? Email { get; set; }
        public DateTime? DateOfBirth { get; set; }
        public string? Gender { get; set; }
        public Guid? CountryID { get; set; }
        public string? Country { get; set; }
        public string? Address { get; set; }
        public bool ReceiveNewsLetters { get; set; }
        public double? Age { get; set; }

        public override bool Equals(object? obj)
        {
            if (obj is null)
                return false;

            if (obj is not PersonResponse other)
                return false;

            return PersonID == other.PersonID &&
                   PersonName == other.PersonName &&
                   Email == other.Email &&
                   DateOfBirth == other.DateOfBirth &&
                   Gender == other.Gender &&
                   CountryID == other.CountryID &&
                   Address == other.Address &&
                   ReceiveNewsLetters == other.ReceiveNewsLetters;
        }

        public override int GetHashCode()
        {
            return HashCode.Combine(PersonID, PersonName, Email, DateOfBirth, Gender, CountryID, Country, Address);
        }

        public override string ToString()
        {
            return $"PersonResponse [PersonId={PersonID}, PersonName={PersonName}, Email={Email}, DateOfBirth={DateOfBirth?.ToString("dd-MMM-yyyy")}, Gender={Gender}, CountryId={CountryID}, Country={Country}, Address={Address}, ReceiveNewsLetters={ReceiveNewsLetters}, Age={Age}]";
        }

        public PersonUpdateRequest ToPersonUpdateRequest()
        {
            return new PersonUpdateRequest
            {
                PersonID = this.PersonID,
                PersonName = this.PersonName,
                Email = this.Email,
                DateOfBirth = this.DateOfBirth,
                Gender = string.IsNullOrEmpty(Gender) ? default : (GenderOptions)Enum.Parse(typeof(GenderOptions), Gender, true),
                Address = this.Address,
                CountryID = this.CountryID,
                ReceiveNewsLetters = this.ReceiveNewsLetters
            };
        }
    }
    public static class PersonExtensions
    {
        /// <summary>
        /// Converts a <see cref="Person"/> instance to a <see cref="PersonResponse"/> object, mapping all relevant
        /// properties for use in API responses or data transfer scenarios.
        /// </summary>
        /// <remarks>The <see cref="Age"/> property in the returned <see cref="PersonResponse"/> is
        /// calculated based on the <see cref="DateOfBirth"/> property, if available. This method is typically used to
        /// prepare data for serialization or transmission in service responses.</remarks>
        /// <param name="person">The <see cref="Person"/> object to convert. Cannot be null.</param>
        /// <returns>A <see cref="PersonResponse"/> object containing the mapped data from the specified <paramref
        /// name="person"/>. Returns a new instance with all properties populated based on the input.</returns>
        public static PersonResponse ToPersonResponse(this Person person)
        {
            return new PersonResponse
            {
                PersonID = person.PersonID,
                PersonName = person.PersonName,
                Email = person.Email,
                DateOfBirth = person.DateOfBirth,
                Gender = person.Gender,
                CountryID = person.CountryID,
                Address = person.Address,
                ReceiveNewsLetters = person.ReceiveNewsLetters,
                Age = person.DateOfBirth != null
                    ? Math.Round((DateTime.Now - person.DateOfBirth.Value).TotalDays / 365.25)
                    : null,
                Country = person.Country?.CountryName
            };

        }

    }
}
