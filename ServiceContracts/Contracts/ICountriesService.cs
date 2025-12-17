using ServiceContracts.DTOs;

namespace ServiceContracts.Contracts
{
    /// <summary>
    /// Represents business logic operations related to countries.
    /// </summary>
    public interface ICountriesService
    {
        /// <summary>
        /// Adds a new country to the system based on the specified request.
        /// </summary>
        /// <param name="countryAddRequest">An object containing the details of the country to add. May be null if no data is provided.</param>
        /// <returns>A <see cref="CountryResponse"/> object containing the result of the add operation, including details of the newly added
        /// country.</returns>
        Task<CountryResponse> AddCountry(CountryAddRequest? countryAddRequest);

        /// <summary>
        /// Retrieves a list of all available countries.
        /// </summary>
        /// <returns>A list of <see cref="CountryResponse"/> objects representing all countries. The list will be empty if no
        /// countries are available.</returns>
        Task<List<CountryResponse>> GetAllCountries();

        /// <summary>
        /// Retrieves information about a country by its unique identifier.
        /// </summary>
        /// <param name="countryId">The unique identifier of the country to retrieve.</param>
        /// <returns>A <see cref="CountryResponse"/> object containing details of the country if found; otherwise, <see
        /// langword="null"/>.</returns>
        Task<CountryResponse?> GetCountryById(Guid? countryId);
    }
}
