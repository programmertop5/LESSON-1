using Microsoft.EntityFrameworkCore;
using EFP48.Data.Entity;

namespace EFP48.Data
{
    public class Db : DbContext
    {
        public DbSet<Category> Categories { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer(
                @"Data Source=(LocalDB)\MSSQLLocalDB;
                Initial Catalog=efp48;
                Integrated Security=True");
        }
    }
}