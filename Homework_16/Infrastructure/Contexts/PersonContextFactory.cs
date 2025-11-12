
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace Infrastructure.Contexts;

public class PersonContextFactory : IDesignTimeDbContextFactory<PersonContext>
{
    public PersonContext CreateDbContext(string[] args)
    {
        var optionsBuilder = new DbContextOptionsBuilder<PersonContext>();
        optionsBuilder.UseSqlServer(
            "Server=localhost,1433;Database=PersonDB;User Id=sa;Password=lUKA_2006LUKA;TrustServerCertificate=True;");

        return new PersonContext(optionsBuilder.Options);
    }
}
