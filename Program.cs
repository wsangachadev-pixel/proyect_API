using Microsoft.EntityFrameworkCore;
using CrudApi.Data;

var builder = WebApplication.CreateBuilder(args);

// ==========================
// 1️⃣ Servicios
// ==========================

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("DefaultConnection")));

var app = builder.Build();

// ==========================
// 2️⃣ Middleware
// ==========================

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

// ==========================
// 3️⃣ Seed de Base de Datos
// ==========================

using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    DbInitializer.Initialize(context);
}

// ==========================
// 4️⃣ Endpoints
// ==========================

app.MapControllers();

app.Run();