using Entities;
using ServiceContracts.Enums;
using ServiceContracts.ValidationAttributes;
using System.ComponentModel.DataAnnotations;

namespace ServiceContracts.DTOs
{
    /// <summary>
    /// a DTO represents a request to add a new person, containing the person's details and preferences.
    /// </summary>
    /// <remarks>This type is typically used to transfer data from user input or external sources when
    /// creating a new person record. All properties are optional unless otherwise specified by validation logic
    /// elsewhere in the application.</remarks>
    public class PersonAddRequest
    {
        [Required(ErrorMessage = "Person Name can't be blank")]
        [MinLength(2, ErrorMessage = "Person Name must be at least 2 characters")]
        public string? PersonName { get; set; }

        [Required(ErrorMessage = "Email can't be blank")]
        [EmailAddress(ErrorMessage = "Email should be a valid email address")]
        public string? Email { get; set; }

        [Required(ErrorMessage = "Date of Birth can't be blank")]
        [MinimumAge(18, ErrorMessage = "Age must be at least 18 years")]
        public DateTime? DateOfBirth { get; set; }

        [Required(ErrorMessage = "Gender can't be blank")]
        public GenderOptions? Gender { get; set; }

        [Required(ErrorMessage = "Please select a country")]
        public Guid? CountryID { get; set; }
        public string? Address { get; set; }
        public bool ReceiveNewsLetters { get; set; }

        /// <summary>
        /// Creates a new <see cref="Person"/> instance populated with the current object's data (Converts <see cref="PersonAddRequest"/> to <see cref="Person"/>).
        /// </summary>
        /// <returns>A <see cref="Person"/> object containing the name, email, date of birth, gender, country identifier,
        /// address, and newsletter subscription status from this instance.</returns>
        public Person ToPerson()
        {
            return new Person
            {
                PersonName = this.PersonName,
                Email = this.Email,
                DateOfBirth = this.DateOfBirth,
                Gender = this.Gender.ToString(),
                CountryID = this.CountryID,
                Address = this.Address,
                ReceiveNewsLetters = this.ReceiveNewsLetters
            };
        }
    }
}