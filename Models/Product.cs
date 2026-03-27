using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InventoryManagementSystem
{
    public class Product
    {
        private static int _nextId = 1;

        private decimal _price;
        private int _stock;
        private int _lowStockThreshold;

        public int Id { get; private set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public int CategoryId { get; set; }
        public int SupplierId { get; set; }

        public decimal Price
        {
            get => _price;
            set
            {
                if (value < 0)
                    throw new ArgumentException("Price cannot be negative.");
                _price = value;
            }
        }

        public int Stock
        {
            get => _stock;
            set
            {
                if (value < 0)
                    throw new ArgumentException("Stock level cannot be negative.");
                _stock = value;
            }
        }

        public int LowStockThreshold
        {
            get => _lowStockThreshold;
            set
            {
                if (value < 0)
                    throw new ArgumentException("Low-stock threshold cannot be negative.");
                _lowStockThreshold = value;
            }
        }

        public decimal TotalValue => _price * _stock;

        public Product(string name, string description, decimal price,
                       int stock, int categoryId, int supplierId,
                       int lowStockThreshold = 10)
        {
            if (string.IsNullOrWhiteSpace(name))
                throw new ArgumentException("Product name cannot be empty.");

            Id = _nextId++;
            Name = name.Trim();
            Description = description != null ? description.Trim() : string.Empty;
            Price = price;
            Stock = stock;
            CategoryId = categoryId;
            SupplierId = supplierId;
            LowStockThreshold = lowStockThreshold;
        }

        public bool IsLowStock() => _stock <= _lowStockThreshold;
        public string GetStatusLabel() => IsLowStock() ? "LOW" : "OK ";
    }
}

