using CrudApi.Models;

namespace CrudApi.Data
{
    public static class DbInitializer
    {
        public static void Initialize(AppDbContext context)
        {
            // Seed Usuarios
            if (!context.Usuarios.Any())
            {
                var usuarios = new Usuario[]
                {
                    new Usuario
                    {
                        Nombre = "Admin",
                        Email = "admin@crudapi.com",
                        FechaCreacion = DateTime.UtcNow
                    },
                    new Usuario
                    {
                        Nombre = "Demo",
                        Email = "demo@crudapi.com",
                        FechaCreacion = DateTime.UtcNow
                    }
                };

                context.Usuarios.AddRange(usuarios);
            }

            // Seed Productos
            if (!context.Productos.Any())
            {
                var productos = new Producto[]
                {
                    new Producto
                    {
                        Description = "Mouse",
                        Manufacturer = "logitec",
                        Price = 15.99m
                    },
                    new Producto
                    {
                        Description = "Teclado",
                        Manufacturer = "logitec",
                        Price = 25.50m
                    }
                };

                context.Productos.AddRange(productos);
            }

            context.SaveChanges();
        }
    }
}