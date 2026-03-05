public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options) { }

    public DbSet<Asset> Assets { get; set; }
    public DbSet<Stock> Stocks { get; set; }
    public DbSet<Procurement> Procurements { get; set; }
    public DbSet<User> Users { get; set; }
}
