using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using TestwebDel.Models;

namespace TestwebDel.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {

        }
        public DbSet<ToDo> ToDos { get; set; }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.Entity<ToDo>().HasData(
                new ToDo { Id = 1, Item = "Sample ToDo Item" },
                new ToDo { Id = 2, Item = "Another ToDo Item" },
                new ToDo { Id = 3, Item = "Third ToDo Item" },
                new ToDo { Id = 4, Item = "Fourth ToDo Item" },
                new ToDo { Id = 5, Item = "Fifth ToDo Item" }
            );
        }
    }
}
