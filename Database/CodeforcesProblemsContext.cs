namespace CodeforcesAPI.Database;

using Microsoft.EntityFrameworkCore;
using CodeforcesAPI.Domain;


public class CodeforcesProblemsContext(DbContextOptions<CodeforcesProblemsContext> options) : DbContext(options)
{
    public DbSet<CodeforcesProblem> CodeforcesProblem => Set<CodeforcesProblem>();
    
}

public class InternalCodeforcesProblemsContext : DbContext
{
    public InternalCodeforcesProblemsContext()
    {
    }

    public InternalCodeforcesProblemsContext(DbContextOptions<InternalCodeforcesProblemsContext> options)
        : base(options)
    {
    }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
      => optionsBuilder.UseSqlite("Data Source=./Database/CodeforcesProblemsDatabase.db");

    public DbSet<CodeforcesProblem> CodeforcesProblem => Set<CodeforcesProblem>();
    public DbSet<CodeforcesContest> CodeforcesContests => Set<CodeforcesContest>();
}