using Microsoft.EntityFrameworkCore;
using CodeAFuture.Models;

namespace CodeAFuture.Data
{
    public class Context(DbContextOptions<Context> options) : DbContext(options)
    {
        public DbSet<Item> Items {  get; set; }
    }
}
