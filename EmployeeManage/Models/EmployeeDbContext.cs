//namespace EmployeeManage.Models
//{
//    public class EmployeeDbContext
//    {
//    }
//}

using Microsoft.EntityFrameworkCore;
using EmployeeManage.Models;

namespace EmployeeApi.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }

        public DbSet<Employee> Employees { get; set; }
    }
}

