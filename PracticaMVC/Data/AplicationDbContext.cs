using Microsoft.EntityFrameworkCore;
using PracticaMVC.Models;

namespace PracticaMVC.Data
{
    public class AplicationDbContext : DbContext
    {
        public AplicationDbContext(DbContextOptions<AplicationDbContext> options) : base(options)
        {

        }

        public DbSet<Contacto> Contactos { get; set; }
    }
}
