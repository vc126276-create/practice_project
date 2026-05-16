using Microsoft.EntityFrameworkCore;
using practice_project.Model;

namespace practice_project.DAta
{
    public class EmpDbcontext:DbContext
    {
        public EmpDbcontext(DbContextOptions<EmpDbcontext> option) : base(option)
        {

        }
        public DbSet<Employee> EmployeeTbl { get; set;  }
    }
}
