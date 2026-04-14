using Microsoft.EntityFrameworkCore;
using Tast_managemant.Models;

namespace Tast_managemant.Data
{
    public class TaskManagementDBContext : DbContext
    {
        public TaskManagementDBContext(DbContextOptions<TaskManagementDBContext> options)
       : base(options)
        {
        }

        public DbSet<TaskItem> Tasks { get; set; }
    }
}
