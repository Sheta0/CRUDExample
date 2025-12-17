using ServiceContracts.DTOs;
using ServiceContracts.Enums;

namespace ServiceContracts.Contracts
{
    public interface IPersonsService
    {
        /// <summary>
        /// Adds a new person to the system using the specified request data.
        /// </summary>
        /// <param name="personAddRequest">An object containing the details of the person to add. If null, throws an ArgumentNullException.</param>
        /// <returns>A PersonResponse object containing the result of the add operation, including the newly created person's
        /// information and any relevant status details.</returns>
        Task<PersonResponse> AddPerson(PersonAddRequest? personAddRequest);

        /// <summary>
        /// Retrieves a list of all persons available in the data source.
        /// </summary>
        /// <returns>A list of <see cref="PersonResponse"/> objects representing all persons. The list will be empty if no
        /// persons are found.</returns>
        Task<List<PersonResponse>> GetAllPersons();

        /// <summary>
        /// Retrieves information about a person using the specified unique identifier.
        /// </summary>
        /// <param name="personId">The unique identifier of the person to retrieve. If <paramref name="personId"/> is <see langword="null"/>,

        /// the method returns <see langword="null"/>.</param>
        /// <returns>A <see cref="PersonResponse"/> containing details of the person if found; otherwise, <see langword="null"/>.</returns>
        Task<PersonResponse?> GetPersonById(Guid? personId);

        /// <summary>
        /// Retrieves a list of persons that match the specified search criteria.
        /// </summary>
        /// <param name="searchBy">The name of the property to search by. This value determines which field of the person records will be
        /// filtered (for example, "PersonName", or "Email"). Cannot be null or empty.</param>
        /// <param name="searchString">The value to search for within the specified property. If null or empty, no filtering is applied and all
        /// persons are returned.</param>
        /// <returns>A list of persons that match the search criteria. Returns all persons if <paramref name="searchString"/> is
        /// null or empty. The list will be empty if no persons match the criteria.</returns>
        Task<List<PersonResponse>> GetFilteredPersons(string searchBy, string? searchString);

        /// <summary>
        /// Returns a new list of persons sorted according to the specified property and sort order.
        /// </summary>
        /// <remarks>The original list is not modified. If an invalid property name is provided for
        /// sortBy, the method may throw an exception.</remarks>
        /// <param name="allPersons">The list of persons to sort. Cannot be null.</param>
        /// <param name="sortBy">The name of the property to sort by. Must correspond to a valid property of the PersonResponse type.</param>
        /// <param name="sortOrder">The sort order to apply to the results. Specify ascending or descending.</param>
        /// <returns>A new list of PersonResponse objects sorted as specified. If the input list is empty, returns an empty list.</returns>
        Task<List<PersonResponse>> GetSortedPersons(List<PersonResponse> allPersons, string sortBy, SortOrderOptions sortOrder);

        /// <summary>
        /// Updates the details of an existing person using the specified update request.
        /// </summary>
        /// <param name="personUpdateRequest">An object containing the updated information for the person. Cannot be null.</param>
        /// <returns>A PersonResponse representing the updated person details.</returns>
        Task<PersonResponse> UpdatePerson(PersonUpdateRequest? personUpdateRequest);

        /// <summary>
        /// Deletes the person identified by the specified unique identifier.
        /// </summary>
        /// <param name="personId">The unique identifier of the person to delete. If <paramref name="personId"/> is null, no action is taken.</param>
        /// <returns>true if the person was successfully deleted; otherwise, false.</returns>
        Task<bool> DeletePerson(Guid? personId);
    }
}
