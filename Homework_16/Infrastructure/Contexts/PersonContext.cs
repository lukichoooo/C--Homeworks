using Core.Entities;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Contexts;

public class PersonContext : DbContext
{
    public PersonContext(DbContextOptions<PersonContext> options)
        : base(options) { }
    public DbSet<Person> Persons { get; set; }
}
