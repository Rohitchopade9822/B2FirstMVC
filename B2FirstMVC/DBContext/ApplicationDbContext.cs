using B2FirstMVC.Models;
using Microsoft.EntityFrameworkCore;

namespace B2FirstMVC.DBContext
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {

        }
        public DbSet<Employee> Employees { get; set; }
    }
   
    
}
