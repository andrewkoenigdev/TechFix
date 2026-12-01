using Microsoft.EntityFrameworkCore;

namespace TechFix.Infrastructure.Data;

public class TechFixDbContext : DbContext
{
    public TechFixDbContext(DbContextOptions<TechFixDbContext> options)
        : base(options)
    {
    }
}