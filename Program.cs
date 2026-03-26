using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InventoryManagementSystem
{
    public class Category
    {
       private static int nextId = 1;

       public int Id { get; private set; }
       public string Name { get; set; }
       public string Description { get; set; }

        public Category(string name, string description)
        {
            if (string.IsNullOrWhiteSpace(Name))
                throw new ArgumentException("Category name cannot be empty.");

            Id = nextId++;
            Name = name.Trim();
            Description = description != null ? description.Trim() : string.Empty;
        }

        public string Getsummary() => $"[{Id:D3}] {Name, -20} | {Description}";
        public override string ToString() => Getsummary();
    }

    public class Supplier
    {
        private static int nextId = 1;
        private string phone;
        private string email;

        public int Id { get; private set; }
        public string Name { get; set; }
        public string ContactPerson { get; set; }

        public string Phone
        {
            get => phone;
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Phone number cannot be empty.");
                phone = value.Trim();
            }
        }

        public string Email
        {
            get => email;
            set
            {
                if (string.IsNullOrWhiteSpace(value) || !value.Contains('@'))
                    throw new ArgumentException("Email must contain  '@'.");
                email = value.Trim();
            }
        }

        public Supplier(string name, string contactPerson, string phone, string email)
        {
            if (string.IsNullOrWhiteSpace(name))
                throw new ArgumentException("Supplier name cannot be empty.");
            Id = nextId++;
            Name = name.Trim();
            ContactPerson = contactPerson != null ? contactPerson.Trim() : string.Empty;
            Phone = phone; 
            Email = email; 
        }

        public string Getsummary() => 
                $"[{Id:D3}] {Name, -22} | {ContactPerson, -18} | {Phone, -14} | {Email}";
    }

    public class Product
    {
        private static int nextId = 1;

        private decimal price;
        private int stock;
        private int lowStockTreshold;

        public int Id { get; private set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public int CategoryId { get; set; }
        public int SupplierId { get; set; }

        public decimal Price
        {
            get => price;
            set
            {
                if (value < 0)
                    throw new ArgumentException("Price cannot be negative.");
                price = value;
            }
        }
        
        public int Stock
        {
            get => stock;
            set
            {
                if (value < 0)
                    throw new ArgumentException("Stock cannot be negative.");
                stock = value;
            }
        }

        public int LowStockTreshold
        {
            get => lowStockTreshold;
            set
            {
                if (value < 0)
                    throw new ArgumentException("Low stock threshold cannot be negative.");
                lowStockTreshold = value;
            }
        }

        public decimal TotalValue => Price * Stock;

        public Product(string name, string description, decimal price, int stock, int categoryId, int supplierId, int lowStockTreshold = 10)
        {
            if (string.IsNullOrWhiteSpace(name))
                throw new ArgumentException("Product name cannot be empty.");

            Id = nextId++;
            Name = name.Trim();
            Description = description != null ? description.Trim() : string.Empty;
            Price = price; 
            Stock = stock;
            CategoryId = categoryId;
            SupplierId = supplierId;
            LowStockTreshold = lowStockTreshold;
        }

        public bool IsLowStock() => stock <= lowStockTreshold;

        public string GetStatusLabel() => IsLowStock() ? "LOW" : "OK ";
    }

    public class User
    {
        private static int nextId = 1;
        public int Id { get; private set; }
        public string Username { get; set; }
        public string Password { get; set; }
        public string Role { get; set; }
        public User(string username, string password, string role)
        {
            if (string.IsNullOrWhiteSpace(username))
                throw new ArgumentException("Username cannot be empty.");
            if (string.IsNullOrWhiteSpace(password))
                throw new ArgumentException("Password cannot be empty.");
            if (string.IsNullOrWhiteSpace(role))
                throw new ArgumentException("Role cannot be empty.");
            Id = nextId++;
            Username = username.Trim();
            Password = password.Trim();
            Role = role.Trim();
        }
    }

    internal class Program
    {
        static void Main(string[] args)
        {
        }
    }
}
