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

        private readonly string passwordHash;

        public int Id { get; private set; }
        public string Username { get; private set; }
        public string FullName { get; set; }
        public UserRole Role { get; private set; }
        public User(string username, string password, string fullname, UserRole role)
        {
            if (string.IsNullOrWhiteSpace(username))
                throw new ArgumentException("Username cannot be empty.");
            if (string.IsNullOrWhiteSpace(password))
                throw new ArgumentException("Password cannot be empty.");
          
            Id = nextId++;
            Username = username.Trim();
            FullName = fullname !=null? fullname.Trim(): username;
            Role = role;
            passwordHash = ComputeHash(password);
        }

        private static string ComputeHash(string input)
        {
            unchecked
            {
                int h = 17;
                foreach (char c in input) h = h * 31 + c;
                return h.ToString("X8");
            }
        }

        public bool Authenticate(string password) => passwordHash == ComputeHash(password);

       public string GetSummary() =>
             $"[{Id:D3}] {Username,-15} | {FullName,-25} | Role: {Role}";

        public override string ToString() => GetSummary();

    }
    
    public enum TransactionType
    {
        ProductAdded,
        ProductUpdated,
        ProductDeleted,
        Restock,
        Deduction
    }

    public class TransactionRecord
    {
        private static int nextId = 1

        public int Id { get; private set; }
        public DateTime Timestamp { get; private set; }
        public TransactionType Type { get; private set; }
        public int ProductId { get; private set; }
        public string ProductName { get; private set; }
        public int QuantityChanged { get; private set; }
        public int StockBefore { get; private set; }
        public int StockAfter { get; private set; }
        public string PerformedBy { get; private set; }
        public string Notes { get; private set; }

       
        public TransactionRecord (TransactionType type, int productId, string productName, int quantityChanged, int stockBefore, int stockAfter, string performedBy, string notes = "")
        {
            Id = nextId++;
            Timestamp = DateTime.Now;
            Type = type;
            ProductId = productId;
            ProductName = productName ?? "Unknown";
            QuantityChanged = quantityChanged;
            StockBefore = stockBefore;
            StockAfter = stockAfter;
            PerformedBy = performedBy ?? "system";
            Notes = notes != null ? notes.Trim() : string.Empty;
        }

        public string GetSummary()
        {
            string qty = QuantityChanged == 0
                ? "  N/A"
                : (QuantityChanged > 0
                    ? "+" + QuantityChanged.ToString()
                    : QuantityChanged.ToString()).PadLeft(5);

            return $"#{Id:D4} | {Timestamp:MM-dd HH:mm} | {Type,-15} | " +
                   $"{ProductName,-22} | Qty:{qty} | " +
                   $"{StockBefore,4} -> {StockAfter,-4} | {PerformedBy}";
        }

        public override string ToString() => GetSummary();

    }



    internal class Program
    {
        static void Main(string[] args)
        {

        }
    }
}
