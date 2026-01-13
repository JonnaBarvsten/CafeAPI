using CafeAPI.Data;
using CafeAPI.Models;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using CafeAPI.Data;

namespace CafeAPI
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.
            builder.Services.AddAuthorization();

            // Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
            builder.Services.AddOpenApi();

            builder.Services.AddDbContext<BeanCodeDbContext>(options =>
            {
                options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"));
            });
            Console.WriteLine(builder.Configuration.GetConnectionString("DefaultConnection"));

            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.MapOpenApi();
            }

            app.UseHttpsRedirection();

            app.UseAuthorization();
            //var options = new DbContextOptionsBuilder<BeanCodeDbContext>().UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")).Options;
            
            //using var dbContext = new BeanCodeDbContext(options);

            app.MapGet("/Products", (BeanCodeDbContext dbContext) =>
            {

                return Results.Ok(dbContext.Products);
            });

            app.MapPost("/Products", (Product product, BeanCodeDbContext dbContext) =>
            {
                if (dbContext.Products.Any(p => p.Name == product.Name) || dbContext.Products.Any(p => p.Id == product.Id))
                {
                    return Results.Conflict(product);
                }

                dbContext.Products.Add(product);
                dbContext.SaveChanges();

                return Results.Ok(product);
            });

            app.MapGet("/Products/{id}", (int id, BeanCodeDbContext dbContext) =>
            {
                return Results.Ok(dbContext.Products.FirstOrDefault(p => p.Id == id));
            });

            app.MapPut("/Products/{id}", (int id, Product product, BeanCodeDbContext dbContext) =>
            {
                var currentProduct = dbContext.Products.SingleOrDefault(p => p.Id == id);
                if (currentProduct == null)
                {
                    return Results.NotFound(product);
                }
                currentProduct.Name = product.Name;
                currentProduct.Description = product.Description;
                currentProduct.Price = product.Price;
                currentProduct.IsAvailable = product.IsAvailable;
                dbContext.Update(currentProduct);
                dbContext.SaveChanges();
                return Results.Ok(currentProduct);
            });

            app.MapDelete("/Products/{id}", (int id, BeanCodeDbContext dbContext) =>
            {
                var product = dbContext.Products.SingleOrDefault(p => p.Id == id);
                if (product == null)
                {
                    return Results.NotFound(product);
                }
                dbContext.Products.Remove(product);
                dbContext.SaveChanges();
                return Results.Ok(product);

            });

            app.MapGet("/Categories", (BeanCodeDbContext dbContext) =>
            {
                return Results.Ok(dbContext.Categories);
            });

            app.MapGet("/Categories/{id}", (int id, BeanCodeDbContext dbContext) =>
            {
                return Results.Ok(dbContext.Categories.SingleOrDefault(c => c.Id == id));

            });

            app.MapPost("/Categories", (Category category, BeanCodeDbContext dbContext) =>
            {
                if (dbContext.Categories.Any(c => c.Name == category.Name || c.Id == category.Id))
                {
                    return Results.Conflict(category);
                }

                dbContext.Categories.Add(category);
                dbContext.SaveChanges();
                return Results.Ok(category);
            });

            app.MapGet("/Categories/{id}/Products", (int id, BeanCodeDbContext dbContext) => 
            {
                if (!dbContext.Categories.Any(c => c.Id == id))
                {
                    return Results.NotFound(id);
                }

                var categoryProducts = dbContext.Products.Where(c => c.CategoryId == id);

                return Results.Ok(categoryProducts);

            });

            app.Run();
        }
    }
}