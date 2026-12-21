using TodoApi.Models;
using Microsoft.EntityFrameworkCore;

namespace TodoApi.Data

{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {
        }

        public DbSet<Todo> Todos { get; set; }
        public DbSet<TodoComment> TodoComments { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
        
            modelBuilder.HasDefaultSchema("61164");

            modelBuilder.Entity<Todo>(entity =>
            {
                entity.HasKey(t => t.Id);

                entity.Property(t => t.Id).ValueGeneratedOnAdd();

            });

            modelBuilder.Entity<TodoComment>(entity =>
            {
                entity.HasKey(tc => tc.Id);

                entity.Property(tc => tc.Id).ValueGeneratedOnAdd();

                entity.HasOne(tc => tc.Todo)
                      .WithMany(t => t.Comments)
                      .HasForeignKey(tc => tc.TodoId)
                      .HasConstraintName("FK_TODO_COMMENTS_TODO_ID")
                      .OnDelete(DeleteBehavior.Restrict); // Not use cascade why?: Becuase it delete parent
            });

            base.OnModelCreating(modelBuilder);
        }
    }
}