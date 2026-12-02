using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace Restaurant.Data
{
    public class ApplicationDbContextFactory
        : IDesignTimeDbContextFactory<ApplicationDbContext>
    {

        public ApplicationDbContext CreateDbContext(string[] args)
        {
            var optionsBuilder = new DbContextOptionsBuilder<ApplicationDbContext>();
            var connectionString = "Server=localhost;Database=resta;Uid=root;Pwd=;";

            optionsBuilder.UseMySql(
               connectionString,
                ServerVersion.AutoDetect(
                    connectionString
                )
            );

            return new ApplicationDbContext(optionsBuilder.Options);
        }
    }
}