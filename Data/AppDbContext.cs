using Microsoft.EntityFrameworkCore;
using Udemy_Learns.Entities;

namespace Udemy_Learns.Data
{
    public class AppDbContext(DbContextOptions options) : DbContext(options)
    {
        public DbSet<AppUsers> Users { get; set; }
    }

    //DBContext is used for session with databases and can be used query and save instance of our entities 

    //DbContext is a combination of the unit of  work and repository patterns.


}
