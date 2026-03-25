using Microsoft.EntityFrameworkCore;
using SustentavelApi.Models;

namespace SustentavelApi.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<AcaoSustentavel> AcoesSustentaveis { get; set; } = null!;

    }
}