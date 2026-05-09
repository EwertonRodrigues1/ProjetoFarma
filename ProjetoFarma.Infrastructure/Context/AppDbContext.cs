using Microsoft.EntityFrameworkCore;
using ProjetoFarma.Domain.Entities;

namespace ProjetoFarma.Infrastructure.Context
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<Usuario> Usuarios { get; set; }
    }
}