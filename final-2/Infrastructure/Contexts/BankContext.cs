
using Core.Entities;
using Microsoft.EntityFrameworkCore;

public class BankContext : DbContext
{
    public BankContext(DbContextOptions<BankContext> options) : base(options) { }

    public DbSet<User> Users { get; set; } = null!;
    public DbSet<Loan> Loans { get; set; } = null!;
}

