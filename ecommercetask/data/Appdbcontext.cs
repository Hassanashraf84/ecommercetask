using ecommercetask.model;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ecommercetask.data
{
    public class AppDBcontext : DbContext
    {
        public DbSet<Customer> Customers { get; set; }
        public DbSet<Order> Orders { get; set; }
        public DbSet<ShippingAddress> ShippingAddresses { get; set; }
       
        public DbSet<OrderItem> OrderItems { get; set; }
        public DbSet<Product> Products { get; set; }
        public DbSet<Category> Categories { get; set; }



        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Product>()
                        .HasOne(p => p.category)
                        .WithMany(p => p.Products)
                        .HasForeignKey(p => p.CategoryId);

            modelBuilder.Entity<Customer>()
                        .HasOne(s => s.ShippingAddress)
                        .WithOne(c => c.Customer)
                        .HasForeignKey<ShippingAddress>(s => s.CustomerId);

            modelBuilder.Entity<Order>()
                        .HasMany(oo => oo.OrderItems)
                        .WithOne(o => o.Order);

            modelBuilder.Entity<Product>()
                        .HasMany(q => q.OrderItems)
                        .WithOne(o => o.Product);


           
                modelBuilder.Entity<Category>().HasData(
                 new Category
                 {
                     Id = 1,
                     Name = "Electronics"
                 },

                      new Category
                      {
                          Id = 2,
                          Name = "Books"
                      },

                     new Category
                     {
                         Id = 3,
                         Name = "Clothing"
                     }
                 );

            modelBuilder.Entity<Product>().HasData(
    new Product
    {
        Id = 1,
            Name = "Laptop",
        Description = "Dell Core i7",
        Price = 25000,
        CategoryId = 1
    },
    new Product
    {
        Id = 2,
        Name = "Mouse",
        Description = "Wireless Mouse",
        Price = 500,
        CategoryId = 1
    },
    new Product
    {
        Id = 3,
        Name = "C# Book",
        Description = "Programming Book",
        Price = 350,
        CategoryId = 2
    },
    new Product
    {
        Id = 4,
        Name = "T-Shirt",
        Description = "Cotton T-Shirt",
        Price = 200,
        CategoryId = 3
    },
    new Product
    {
        Id = 5,
        Name = "Keyboard",
        Description = "Mechanical Keyboard",
        Price = 1200,
        CategoryId = 1
    }
);
            modelBuilder.Entity<Customer>().HasData(
    new Customer
    {
        Id = 1,
        Name = "Ahmed"
    },
    new Customer
    {
        Id = 2,
        Name = "Hassan"
    }
);
            modelBuilder.Entity<ShippingAddress>().HasData(
    new ShippingAddress
    {
        Id = 1,
        City = "Cairo",
        Street = "Nasr City",
        CustomerId = 1
    },
    new ShippingAddress
    {
        Id = 2,
        City = "Alex",
        Street = "Smouha",
        CustomerId = 2
    }
);
            modelBuilder.Entity<Order>().HasData(
    new Order
    {
        Id = 1,
        CustomerId = 1,
        OrderDate = new DateTime(2026, 7, 21)
    },
    new Order
    {
        Id = 2,
        CustomerId = 2,
        OrderDate = new DateTime(2026, 7, 22)
    }
);
            modelBuilder.Entity<OrderItem>().HasData(
    new OrderItem
    {
        Id = 1,
        OrderId = 1,
        ProductId = 1,
        Quantity = 1
    },
    new OrderItem
    {
        Id = 2,
        OrderId = 1,
        ProductId = 2,
        Quantity = 2
    },
    new OrderItem
    {
        Id = 3,
        OrderId = 2,
        ProductId = 3,
        Quantity = 1
    },
    new OrderItem
    {
        Id = 4,
        OrderId = 2,
        ProductId = 5,
        Quantity = 1
    }
);
        }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer("Server=.;Database=EcommerceDB;Trusted_Connection=True;TrustServerCertificate=True;");


        }
    }
}
