using Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using RepositoryContracts;
using System.Linq.Expressions;

namespace Repositories
{
    public class PersonsRepository(AppDbContext appDbContext, ILogger<PersonsRepository> logger) : IPersonsRepository
    {
        public async Task<Person> AddPerson(Person person)
        {
            await appDbContext.AddAsync(person);
            await appDbContext.SaveChangesAsync();

            return person;
        }

        public async Task<bool> DeletePersonByID(Guid personID)
        {
            appDbContext.Persons.RemoveRange(
                appDbContext.Persons.Where(person => person.PersonID == personID)
            );

            int rowsDeleted = await appDbContext.SaveChangesAsync();

            return rowsDeleted > 0;
        }

        public async Task<List<Person>> GetAllPersons()
        {
            logger.LogInformation("GetAllPersons called");
            return await appDbContext.Persons.Include(nameof(Person.Country)).ToListAsync();
        }

        public async Task<List<Person>> GetFilteredPersons(Expression<Func<Person, bool>> predicate)
        {
            logger.LogInformation("GetFilteredPersons called");
            return await appDbContext.Persons.Include(nameof(Person.Country)).Where(predicate).ToListAsync();
        }

        public async Task<Person?> GetPersonByID(Guid personID)
        {
            return await appDbContext.Persons.Include(nameof(Person.Country)).FirstOrDefaultAsync(person => person.PersonID == personID);
        }

        public async Task<Person> UpdatePerson(Person person)
        {
            Person? existingPerson = await appDbContext.Persons.FindAsync(person.PersonID);

            if (existingPerson == null)
            {
                return person;
            }

            existingPerson.PersonName = person.PersonName;
            existingPerson.Email = person.Email;
            existingPerson.DateOfBirth = person.DateOfBirth;
            existingPerson.Gender = person.Gender;
            existingPerson.CountryID = person.CountryID;
            existingPerson.Address = person.Address;
            existingPerson.ReceiveNewsLetters = person.ReceiveNewsLetters;

            await appDbContext.SaveChangesAsync();
            return existingPerson;
        }
    }
}
