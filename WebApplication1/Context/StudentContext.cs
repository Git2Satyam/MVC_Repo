using Microsoft.EntityFrameworkCore;
using WebApplication1.Context.Entities;

namespace WebApplication1.Context
{
    public class StudentContext: DbContext
    {
        public StudentContext(DbContextOptions<StudentContext> options): base(options)
        {
        }

        public DbSet<Students> StudentTable { get; set; }

        public void OnModelCreating(ModelBuilder builder)
        {
            builder.ApplyConfigurationsFromAssembly(typeof(StudentContext).Assembly);
        }
    }

   
}
