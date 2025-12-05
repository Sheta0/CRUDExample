using Entities;

namespace ServiceContracts.DTOs
{
    /// <summary>
    /// DTO Class that is used as return type for most of CountryService methods
    /// </summary>
    public class CountryResponse
    {
        public Guid CountryID { get; set; }
        public string? CountryName { get; set; }


        // Overriding Equals and GetHashCode methods to compare CountryResponse objects based on their properties values
        public override bool Equals(object? obj)
        {
            if (obj is null)
                return false;

            if (obj is not CountryResponse other)
                return false;

            return CountryID == other.CountryID && CountryName == other.CountryName;
        }

        public override int GetHashCode()
        {
            return HashCode.Combine(CountryID, CountryName);
        }
    }

    public static class CountryExtensions
    {
        public static CountryResponse ToCountryResponse(this Country country)
        {
            return new CountryResponse()
            {
                CountryID = country.CountryID,
                CountryName = country.CountryName
            };
        }
    }
}
