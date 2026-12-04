using Microsoft.EntityFrameworkCore;
using EmployeesManagement.Models;
using DepartmentsManagement.Models;
namespace EmployeesManagement.Data
{
public class ApplicationDbContext : DbContext
{
public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
{
}
public DbSet<Employee> Employees { get; set; }
<<<<<<< HEAD
public DbSet<Department> Departments { get; set; }
}
=======

public DbSet<Department> Departments {get; set; }
>>>>>>> e773093 (mod6)
}
