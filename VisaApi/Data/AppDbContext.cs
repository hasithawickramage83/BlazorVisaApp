using Microsoft.EntityFrameworkCore;
using VisaApi.Models;

namespace VisaApi.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options) { }

        public DbSet<VisaRule> VisaRules { get; set; }
    }
}
