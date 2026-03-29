using Microsoft.EntityFrameworkCore;

namespace Szott.KatalogKuchenny.DAOSQL
{
    public class KuchennyContext : DbContext
    {
        public DbSet<Product> Products { get; set; }
        public DbSet<Producer> Producers { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            string dbName = "KuchennyKatalog.db";
            optionsBuilder.UseSqlite($"Data Source={dbName}");

            optionsBuilder.UseLazyLoadingProxies();
        }
    }
}
