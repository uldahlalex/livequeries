using Microsoft.EntityFrameworkCore;

namespace livequeriesdemo;

public class AppDb(DbContextOptions<AppDb> options) : DbContext(options)
{
    public DbSet<MyEntity> Entities { get; set; }
}

public class MyEntity
{
    public int Id { get; set; }
    public string MyProperty { get; set; }
}