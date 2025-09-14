using AngularApp4.Server.Models.Domain;
using Microsoft.EntityFrameworkCore;

namespace AngularApp4.Server.Data
{
    public class MVCDemoDBContext : DbContext
    {
        public MVCDemoDBContext(DbContextOptions options) : base(options)
        {
        }

        public DbSet<Employee> Employees { get; set; }
    }
}
