using CamelAPI.Data;
using CamelAPI.Models;
using Microsoft.EntityFrameworkCore;
namespace CamelAPI.Endpoint
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.
            builder.Services.AddAuthorization();


            var connectionString = builder.Configuration.GetConnectionString("Camels") ?? "Data Source=camels.db";
            builder.Services.AddSqlite<CamelDbContext>(connectionString);

            // Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen();

            var app = builder.Build();

            using (var scope = app.Services.CreateScope())
            {
                var db = scope.ServiceProvider.GetRequiredService<CamelDbContext>();
                db.Database.EnsureCreated();
            }

            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI();
            }

            app.UseHttpsRedirection();

            app.UseAuthorization();

            // GET LIST ALL
            app.MapGet("/camels", async (CamelDbContext db) =>
            {
                var camels = await db.Camels.ToListAsync();
                return Results.Ok(camels);
            });

            // GET BY ID
            app.MapGet("/camels/{id}", async (int id, CamelDbContext db) =>
                await db.Camels.FindAsync(id) is Camel camel
                    ? Results.Ok(camel)
                    : Results.NotFound());

            // POST 
            app.MapPost("/camels", async (Camel camel, CamelDbContext db) => {
                if (camel.HumpCount < 1 || camel.HumpCount > 2)
                    return Results.BadRequest("A púpok száma 1 vagy 2 lehet.");

                db.Camels.Add(camel);
                await db.SaveChangesAsync();
                return Results.Created($"/camels/{camel.Id}", camel);
            });

            // PUT 
            app.MapPut("/camels/{id}", async (int id, Camel inputCamel, CamelDbContext db) => {
                var camel = await db.Camels.FindAsync(id);
                if (camel is null) return Results.NotFound();

                camel.Name = inputCamel.Name;
                camel.Color = inputCamel.Color;
                camel.HumpCount = inputCamel.HumpCount;
                camel.LastFed = inputCamel.LastFed;

                await db.SaveChangesAsync();
                return Results.NoContent();
            });

            // DELETE
            app.MapDelete("/camels/{id}", async (int id, CamelDbContext db) => {
                if (await db.Camels.FindAsync(id) is Camel camel)
                {
                    db.Camels.Remove(camel);
                    await db.SaveChangesAsync();
                    return Results.NoContent();
                }
                return Results.NotFound();
            });

            app.Run();
        }
    }
}
