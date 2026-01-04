using Microsoft.EntityFrameworkCore;
using CleanProject.Domain.Entities;

namespace CleanProject.Infrastructure.Data;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) { }

    public DbSet<User> UserAccounts { get; set; } // Keeping property name for mapping consistency if needed, but changing type to User
    public DbSet<Project> Projects { get; set; }
    public DbSet<District> Districts { get; set; }
    public DbSet<Donor> Donors { get; set; }
    public DbSet<AreaOffice> AreaOffices { get; set; }
    public DbSet<LedgerGroup> LedgerGroups { get; set; }
    public DbSet<LedgerSubGroup> LedgerSubGroups { get; set; }
    public DbSet<Ledger> Ledgers { get; set; }
    public DbSet<ProjectQuarterPeriod> ProjectQuarterPeriods { get; set; }
    public DbSet<Budget> Budgets { get; set; }
    public DbSet<Expense> Expenses { get; set; }
    public DbSet<ProjectWithArea> ProjectWithAreas { get; set; }
    public DbSet<UserProjectMapping> UserProjectMappings { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        
        // Custom mappings if necessary, e.g. if table names differ from property names
        modelBuilder.Entity<User>().ToTable("tblLogIn");
    }
}
