using Microsoft.EntityFrameworkCore;
using Restaurant.Models;
using Restaurant.Utils;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Restaurant.Data
{
    public class ApplicationDbContext : DbContext
    {
        public DbSet<User> Users { get; set; }
        public DbSet<Meal> Meals { get; set; }
        public DbSet<Cart> Carts { get; set; }
        public DbSet<CartItem> CartItems { get; set; }

        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
        {
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<User>().HasIndex(x => x.Username).IsUnique();
            modelBuilder.Entity<User>().HasIndex(x => x.Email).IsUnique();
            modelBuilder.Entity<Meal>().HasIndex(x => x.Name).IsUnique();

            

            modelBuilder.Entity<Cart>().HasData(
                new Cart
                {
                    Id = 1,
                    UserId = 1
                });

            modelBuilder.Entity<User>().HasData(
                new User
                {
                    Id = 1,
                    FirstName = "Test",
                    LastName = "Test",
                    Username = "admin",
                    Email = "a@a.com",
                    Password = "$2a$12$fvbcGUP2tooQVBiO7ejiauRNeZU2Lns9d2tpG.5TwnCsYdvgUVXRi",
                    // Fixed value: seed data must be identical on every model build, or EF sees pending changes.
                    CreatedAt = new DateTime(2026, 12, 2, 18, 5, 45, 696, DateTimeKind.Utc).AddTicks(1892)
                });

            modelBuilder.Entity<Meal>().HasData(
                new Meal { Id = 1, Name = "Margherita Pizza", Description = "Tomato sauce, mozzarella, fresh basil", Price = 8.50m },
                new Meal { Id = 2, Name = "Spaghetti Carbonara", Description = "Egg, pecorino, guanciale, black pepper", Price = 10.90m },
                new Meal { Id = 3, Name = "Caesar Salad", Description = "Romaine, croutons, parmesan, Caesar dressing", Price = 7.20m },
                new Meal { Id = 4, Name = "Beef Burger", Description = "Beef patty, cheddar, lettuce, tomato, fries", Price = 11.50m },
                new Meal { Id = 5, Name = "Goulash Soup", Description = "Beef, paprika, potatoes, carrots", Price = 6.80m },
                new Meal { Id = 6, Name = "Chocolate Lava Cake", Description = "Warm chocolate cake with a molten center", Price = 5.40m });

            modelBuilder.Entity<User>()
                .HasOne(x => x.Cart)
                .WithOne(x => x.User)
                .HasForeignKey<Cart>(x => x.UserId)
                .IsRequired()
                .OnDelete(DeleteBehavior.Cascade);


            modelBuilder.Entity<CartItem>()
                .HasOne(x => x.Cart)
                .WithMany(x => x.Items)
                .HasForeignKey(x => x.CartId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<CartItem>()
               .HasOne(ci => ci.Meal)
               .WithMany()
               .HasForeignKey(ci => ci.MealId)
               .OnDelete(DeleteBehavior.Restrict);


        }
    }
}
