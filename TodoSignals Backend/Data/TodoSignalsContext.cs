using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using TodoSignals_Backend.Models;

namespace TodoSignals_Backend.Data
{
    public class TodoSignalsContext : IdentityDbContext<UserModel>
    {
        public TodoSignalsContext(DbContextOptions<TodoSignalsContext> options) : base(options) { }

        public DbSet<TodoListModel> TodoLists { get; set; }
        public DbSet<TodoTaskModel> TodoTasks {  get; set; }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            builder.Entity<TodoListModel>(list =>
            {
                list.Property(l => l.BackgroundColor).HasDefaultValue(ListAppearance.DefaultBackgroundColor);
                list.Property(l => l.FontSize).HasDefaultValue(ListAppearance.DefaultFontSize);
            });
        }
    }
}
