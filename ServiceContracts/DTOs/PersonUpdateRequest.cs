using Entities;
using ServiceContracts.Enums;
using ServiceContracts.ValidationAttributes;
using System.ComponentModel.DataAnnotations;

namespace ServiceContracts.DTOs
{
    /// <summary>
    /// Represents a request to update an existing person's details, including name, email, date of birth, gender,
    /// country, address, and newsletter subscription status.
    /// </summary>
    /// <remarks>This type is typically used as a data transfer object in update operations for person
    /// records. All required fields must be provided and meet validation constraints for the request to be considered
    /// valid.</remarks>
    public class PersonUpdateRequest
    {
        [Required(ErrorMessage = "Person ID can't be blank")]
        public Guid PersonID { get; set; }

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
        /// Converts the current <see cref="PersonUpdateRequest"/> instance into a <see cref="Person"/> entity.
        /// </summary>
        /// <returns>A <see cref="Person"/> entity populated with the values from this update request.</returns>
        public Person ToPerson()
        {
            return new Person
            {
                PersonID = this.PersonID,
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
