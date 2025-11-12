using Microsoft.EntityFrameworkCore;

namespace EmployeeManagement;

public class AppDbContext:DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
        DbSet<Employee> employees= Set<Employee>();
    }
}