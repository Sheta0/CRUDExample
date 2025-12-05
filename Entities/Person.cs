namespace Entities
{
    /// <summary>
    /// Represents an individual person, including personal and contact information such as name, email address, date of
    /// birth, and country.
    /// </summary>
    public class Person
    {
        public Guid PersonId { get; set; }
        public string? PersonName { get; set; }
        public string? Email { get; set; }
        public DateTime? DateOfBirth { get; set; }
        public string? Gender { get; set; }
        public Guid? CountryId { get; set; }
        public string? Address { get; set; }
        public bool RecieveNewsLetters { get; set; }
    }
}
