using Microsoft.EntityFrameworkCore;

public sealed class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<Product> Products { get; set; }
    public DbSet<Category> Categories { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Product>(entity =>
        {
            entity.HasKey(p => p.Id);
            entity.Property(p => p.Name).IsRequired().HasMaxLength(100);
            entity.Property(p => p.Price).HasColumnType("decimal(18,2)");
            // Relación: un producto pertenece a una sola categoría.
            // Category es la propiedad que EF llena al usar .Include(p => p.Category). HasOne requiere que se pase una clase.
            entity.HasOne(p => p.Category)
                  // Una categoría puede tener muchos productos.
                  .WithMany()
                  // Clave foránea: columna de Products que guarda el Id de la categoría.
                  .HasForeignKey(p => p.CategoryId)
                  // No permite eliminar una categoría que todavía tiene productos asociados.
                  .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<Category>(entity =>
        {
            entity.HasKey(c => c.Id);
            entity.Property(c => c.Name).IsRequired().HasMaxLength(50);
        });
    }
}