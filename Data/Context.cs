using Microsoft.EntityFrameworkCore;
using CodeAFuture.Models;

namespace CodeAFuture.Data
{
    public class Context(DbContextOptions<Context> options) : DbContext(options)
    {
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
      modelBuilder.Entity<ItemClient>().HasKey(iClient => new
      {
        iClient.ItemId,
        iClient.ClientId,
      });

      modelBuilder.Entity<ItemClient>().HasOne(i => i.Item).WithMany(ic => ic.ItemClients).HasForeignKey(i => i.ItemId);
      modelBuilder.Entity<ItemClient>().HasOne(c => c.Client).WithMany(ic => ic.ItemClients).HasForeignKey(c => c.ClientId);

      modelBuilder.Entity<Item>().HasData(
        new Item { Name = "Item 1", ID = 4, Price = 100.99, SerialNumberId = 10}
      );

      modelBuilder.Entity<SerialNumber>().HasData(
        new SerialNumber { Id = 10, Name = "ABC-123", ItemId = 4}
      );

      modelBuilder.Entity<Category>().HasData(
        new Category { Id = 1, Name = "Electronics"},
        new Category { Id = 2, Name = "Books" }
      );

      base.OnModelCreating(modelBuilder);
    }
        public DbSet<Item> Items {  get; set; }
        public DbSet<SerialNumber> SerialNumbers { get; set; }
        public DbSet<Category> Categories { get; set; }
        public DbSet<Client> Clients { get; set; }
    public DbSet<ItemClient> ItemClients { get; set; }
    }
}
