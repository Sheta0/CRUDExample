using System.ComponentModel.DataAnnotations;

namespace Entities
{
    /// <summary>
    /// Represents a country, including its unique identifier, name, and associated persons.
    /// </summary>
    public class Country
    {
        [Key]
        public Guid CountryID { get; set; }
        public string? CountryName { get; set; }

        public virtual ICollection<Person>? Persons { get; set; }
    }
}
