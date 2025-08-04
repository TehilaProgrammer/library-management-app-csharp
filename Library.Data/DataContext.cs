using Library.Core.Models;
using Microsoft.EntityFrameworkCore;



namespace Library.Data
{
    public class DataContext:DbContext
    {
        public DbSet<Book> Books { get; set; }

        public DbSet<Order> Orders { get; set; }

        public DbSet<Category> Categories { get; set; }

        public DbSet<Client> Clients { get; set; }

        public DbSet<Node> Nodes { get; set; }

        public DataContext(DbContextOptions<DataContext> options) : base(options) { }

    }
}