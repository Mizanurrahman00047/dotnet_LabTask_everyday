using LabTask_everyday.Models;
using Microsoft.EntityFrameworkCore;

namespace LabTask_everyday.EF
{
    public class CompanyContext : DbContext
    {
        public CompanyContext(DbContextOptions<CompanyContext> options) : base(options) { }
        public DbSet<Department> Departments { get; set; }
        public DbSet<Employee> Employees { get; set; }



        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Department>().HasData(
            new Department { DepartmentId = 1, DepartmentName = "Computer Science" },
            new Department { DepartmentId = 2, DepartmentName = "Human Resources" },
            new Department { DepartmentId = 3, DepartmentName = "Finance" }
            );
            modelBuilder.Entity<Employee>().HasData(
             new Employee
             {
                 EmployeeId = 1,
                 FullName = "John Doe",
                 Designation = "Software Engineer",
                 Salary = 60000,
                 DepartmentId = 1
             },
             new Employee
             {
                 EmployeeId = 2,
                 FullName = "Jane Smith",
                 Designation = "HR Manager",
                 Salary = 75000,
                 DepartmentId = 2
             },
             new Employee
             {
                 EmployeeId = 3,
                 FullName = "Michael Johnson",
                 Designation = "Financial Analyst",
                 Salary = 70000,
                 DepartmentId = 3
             }

            );
        }

    }
}





