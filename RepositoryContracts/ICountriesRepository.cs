using Entities;

namespace RepositoryContracts
{
    /// <summary>
    /// Defines a contract for accessing and managing country data within a data store.
    /// </summary>
    public interface ICountriesRepository
    {
        /// <summary>
        /// Adds a new country to the data store asynchronously.
        /// </summary>
        /// <param name="country">The country to add. Cannot be null.</param>
        /// <returns>A task that represents the asynchronous operation. The task result contains the added country, including any
        /// updated fields such as generated identifiers.</returns>
        Task<Country> AddCountry(Country country);

        /// <summary>
        /// Asynchronously retrieves a list of all available countries.
        /// </summary>
        /// <returns>A task that represents the asynchronous operation. The task result contains a list of <see cref="Country"/>
        /// objects representing all countries. The list will be empty if no countries are available.</returns>
        Task<List<Country>> GetAllCountries();

        /// <summary>
        /// Retrieves the country associated with the specified unique identifier.
        /// </summary>
        /// <param name="countryID">The unique identifier of the country to retrieve.</param>
        /// <returns>A task that represents the asynchronous operation. The task result contains the <see cref="Country"/> if
        /// found; otherwise, <see langword="null"/>.</returns>
        Task<Country?> GetCountryByID(Guid countryID);

        /// <summary>
        /// Asynchronously retrieves a country by its name.
        /// </summary>
        /// <param name="countryName">The name of the country to search for. Cannot be null or empty.</param>
        /// <returns>A task that represents the asynchronous operation. The task result contains the <see cref="Country"/> if
        /// found; otherwise, <see langword="null"/>.</returns>
        Task<Country?> GetCountryByName(string countryName);
    }
}
