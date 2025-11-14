using Microsoft.EntityFrameworkCore;
using nov13parcial.Models;

namespace nov13parcial.Data
{
 
    public class InventarioContext : DbContext
    {
        public InventarioContext(DbContextOptions<InventarioContext> options) : base(options)
        {
        }

        public DbSet<Producto> Productos => Set<Producto>();
        public DbSet<Categoria> Categorias => Set<Categoria>();
        public DbSet<Proveedor> Proveedores => Set<Proveedor>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Categoria>().HasData(
                new Categoria { Id = 1, Nombre = "Tecnología", Descripcion = "Dispositivos y accesorios electrónicos" },
                new Categoria { Id = 2, Nombre = "Oficina", Descripcion = "Material de escritorio y oficina" }
            );

            modelBuilder.Entity<Proveedor>().HasData(
                new Proveedor { Id = 1, RazonSocial = "Proveedor Central S.R.L.", Contacto = "central@proveedores.com" },
                new Proveedor { Id = 2, RazonSocial = "Distribuidora Andina", Contacto = "ventas@andina.com" }
            );

            modelBuilder.Entity<Producto>().HasData(
                new Producto
                {
                    Id = 1,
                    Nombre = "Mouse inalámbrico",
                    DescripcionCorta = "Mouse óptico USB",
                    Precio = 80,
                    Stock = 50,
                    CategoriaId = 1,
                    ProveedorId = 1
                },
                new Producto
                {
                    Id = 2,
                    Nombre = "Teclado mecánico",
                    DescripcionCorta = "Teclado retroiluminado",
                    Precio = 250,
                    Stock = 20,
                    CategoriaId = 1,
                    ProveedorId = 2
                },
                new Producto
                {
                    Id = 3,
                    Nombre = "Resma de papel A4",
                    DescripcionCorta = "500 hojas blancas A4",
                    Precio = 35,
                    Stock = 100,
                    CategoriaId = 2,
                    ProveedorId = 1
                }
            );
        }
    }
}
