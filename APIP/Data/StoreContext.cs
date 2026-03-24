using Microsoft.EntityFrameworkCore;
using APIP.Entities;

namespace APIP.Data;

public class StoreContext(DbContextOptions options) : DbContext(options)
{
    public DbSet<Product> Products { get; set; }
}
