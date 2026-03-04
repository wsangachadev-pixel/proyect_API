using CrudApi.Models;

namespace CrudApi.Data
{
    public static class DbInitializer
    {
        public static void Initialize(AppDbContext context)
        {
            // Si ya hay datos, no hace nada
            if (context.Usuarios.Any())
                return;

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
            context.SaveChanges();
        }
    }
}