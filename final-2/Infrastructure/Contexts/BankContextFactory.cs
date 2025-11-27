using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

public class BankContextFactory : IDesignTimeDbContextFactory<BankContext>
{
    public BankContext CreateDbContext(string[] args)
    {
        var optionsBuilder = new DbContextOptionsBuilder<BankContext>();
        optionsBuilder.UseSqlServer("Server=localhost,1433;Database=BankingSystem;User Id=sa;Password=lUKA_LOCAL;TrustServerCertificate=True;");

        return new BankContext(optionsBuilder.Options);
    }
}
