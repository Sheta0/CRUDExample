using Entities;
using System.Linq.Expressions;

namespace RepositoryContracts
{
    public interface IPersonsRepository
    {
        /// <summary>
        /// Asynchronously adds a new person to the data store.
        /// </summary>
        /// <param name="person">The person to add. Cannot be null.</param>
        /// <returns>A task that represents the asynchronous operation. The task result contains the added person, including any
        /// updated properties such as the assigned identifier.</returns>
        Task<Person> AddPerson(Person person);

        /// <summary>
        /// Asynchronously retrieves a list of all persons.
        /// </summary>
        /// <returns>A task that represents the asynchronous operation. The task result contains a list of <see cref="Person"/>
        /// objects representing all persons. The list will be empty if no persons are found.</returns>
        Task<List<Person>> GetAllPersons();

        /// <summary>
        /// Asynchronously retrieves a person by their unique identifier.
        /// </summary>
        /// <param name="personID">The unique identifier of the person to retrieve.</param>
        /// <returns>A task that represents the asynchronous operation. The task result contains the person with the specified
        /// identifier, or <see langword="null"/> if no matching person is found.</returns>
        Task<Person?> GetPersonByID(Guid personID);

        /// <summary>
        /// Asynchronously retrieves a list of persons that satisfy the specified filter criteria.
        /// </summary>
        /// <param name="predicate">A LINQ expression that defines the conditions each person must meet to be included in the result. Cannot be
        /// null.</param>
        /// <returns>A task that represents the asynchronous operation. The task result contains a list of persons matching the
        /// filter. The list is empty if no persons match the criteria.</returns>
        Task<List<Person>> GetFilteredPersons(Expression<Func<Person, bool>> predicate);

        /// <summary>
        /// Deletes the person record with the specified unique identifier.
        /// </summary>
        /// <param name="personID">The unique identifier of the person to delete.</param>
        /// <returns>A task that represents the asynchronous operation. The task result is <see langword="true"/> if the person
        /// was successfully deleted; otherwise, <see langword="false"/>.</returns>
        Task<bool> DeletePersonByID(Guid personID);

        /// <summary>
        /// Updates the specified person with new information asynchronously.
        /// </summary>
        /// <param name="person">The person object containing updated information. The object's identifier must correspond to an existing
        /// person. Cannot be null.</param>
        /// <returns>A task that represents the asynchronous operation. The task result contains the updated person object.</returns>
        Task<Person> UpdatePerson(Person person);
    }
}
