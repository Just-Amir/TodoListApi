using Microsoft.EntityFrameworkCore;

namespace TodoList
{
    public class TodoListContext : DbContext
    {
        public DbSet<TodoItem> TodoItems { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer(
                "Server=.;Database=TodoList;Integrated Security=True;TrustServerCertificate=True;");
        }
    }
}


