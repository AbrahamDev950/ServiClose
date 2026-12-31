using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using ServiClose.Entidades;

namespace ServiClose.Data;
/// <summary>
/// Representa el contexto de la base de datos para la aplicación ServiClose.
/// </summary>
public class ApplicationDbContext : IdentityDbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
    {
    }

    /// <summary>
    /// Entidades de la base de datos.
    /// </summary>
    public DbSet<Negocio> Negocios => Set<Negocio>();
    public DbSet<Categoria> Categorias => Set<Categoria>();
    public DbSet<NegocioCategoria> NegocioCategorias => Set<NegocioCategoria>();

    /// <summary>
    /// Configura las relaciones entre las entidades y las claves primarias compuestas.
    /// </summary>
    /// <param name="modelBuilder"></param>
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        
        
        modelBuilder.Entity<NegocioCategoria>()
            .HasKey(nc => new { nc.NegocioId, nc.CategoriaId });

        modelBuilder.Entity<NegocioCategoria>()
            .HasOne(nc => nc.Negocio)
            .WithMany(n => n.NegocioCategorias)
            .HasForeignKey(nc => nc.NegocioId);

        modelBuilder.Entity<NegocioCategoria>()
            .HasOne(nc => nc.Categoria)
            .WithMany(c => c.NegocioCategorias)
            .HasForeignKey(nc => nc.CategoriaId);
        
        
        // Restricciones y configuraciones adicionales para las entidades Negocio y Categoria
        modelBuilder.Entity<Negocio>(entity =>
        {
            entity.Property(n => n.Nombre)
                .HasMaxLength(120)
                .IsRequired();

            entity.Property(n => n.Descripcion)
                .HasMaxLength(1000)
                .IsRequired();

            entity.Property(n => n.Email)
                .HasMaxLength(150)
                .IsRequired();

            entity.Property(n => n.Telefono)
                .HasMaxLength(20)
                .IsRequired();

            entity.Property(n => n.Website)
                .HasMaxLength(255);

            entity.Property(n => n.CoverImagenUrl)
                .HasMaxLength(500);
            
            entity.HasIndex(n => n.Nombre).IsUnique();
            entity.HasIndex(n => n.Email).IsUnique();
            entity.HasIndex(n => n.Telefono).IsUnique();
        });

        modelBuilder.Entity<Categoria>(entity =>
        {
            entity.Property(c => c.Nombre)
                .HasMaxLength(80)
                .IsRequired();

            entity.Property(c => c.Descripcion)
                .HasMaxLength(300);
            
            entity.HasIndex(c => c.Nombre).IsUnique();
        });
    }
}

