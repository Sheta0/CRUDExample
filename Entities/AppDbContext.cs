using Microsoft.EntityFrameworkCore;
using System.Text.Json;

namespace Entities
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {

        }

        public virtual DbSet<Country> Countries { get; set; }
        public virtual DbSet<Person> Persons { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Country>().ToTable("Countries");
            modelBuilder.Entity<Person>().ToTable("Persons");

            // Seed Countries
            string countriesJson = File.ReadAllText("countries.json");
            JsonSerializer.Deserialize<List<Country>>(countriesJson)?
                          .ForEach(country => modelBuilder.Entity<Country>().HasData(country));

            // Seed Persons
            string personsJson = File.ReadAllText("persons.json");
            JsonSerializer.Deserialize<List<Person>>(personsJson)?
                          .ForEach(person => modelBuilder.Entity<Person>().HasData(person));
        }
    }
}
