using EmployeePortal.Models.Entities;
using Microsoft.EntityFrameworkCore;

namespace EmployeePortal.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) //dbcontect options should passed to the base class
        {
            
        }
        public DbSet<Employee> Employess { get; set; }
    } 
}
