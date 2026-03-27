using InventoryManagementSystem;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InventoryManagementSystem
{
    public class InventoryManager
    {
        private readonly List<Product> _products = new List<Product>();
        private readonly List<Category> _categories = new List<Category>();
        private readonly List<Supplier> _suppliers = new List<Supplier>();
        private readonly List<User> _users = new List<User>();
        private readonly List<TransactionRecord> _transactions = new List<TransactionRecord>();

        public User CurrentUser { get; private set; }

        public InventoryManager()
        {
            SeedData();
        }

        private void SeedData()
        {

            _users.Add(new User("admin", "admin123", "System Administrator", UserRole.Admin));
            _users.Add(new User("staff", "staff123", "Staff Member", UserRole.Staff));

            _categories.Add(new Category("Electronics", "Electronic devices and gadgets"));
            _categories.Add(new Category("Office Supplies", "Stationery and office materials"));
            _categories.Add(new Category("Beverages", "Drinks and refreshments"));

            _suppliers.Add(new Supplier("TechWorld Inc.", "Mark Santos", "09171234567", "mark@techworld.ph"));
            _suppliers.Add(new Supplier("OfficeDepot PH", "Ana Reyes", "09281234567", "ana@officedepot.ph"));
            _suppliers.Add(new Supplier("DrinksCo", "Carlo Lim", "09391234567", "carlo@drinksco.ph"));

            _products.Add(new Product("USB-C Hub", "7-in-1 USB-C Hub", 899.00m, 50, 1, 1, 10));
            _products.Add(new Product("Wireless Mouse", "Ergonomic wireless mouse", 650.00m, 30, 1, 1, 5));
            _products.Add(new Product("Ballpen Box", "Box of 12 ballpens", 85.00m, 8, 2, 2, 10));
            _products.Add(new Product("Mineral Water 1L", "Purified mineral water", 25.00m, 120, 3, 3, 20));
            _products.Add(new Product("Sticky Notes", "Colorful sticky notes", 45.00m, 4, 2, 2, 5));
        }

        public bool Login(string username, string password)
        {
            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
                return false;

            User found = null;
            foreach (var u in _users)
            {
                if (u.Username.Equals(username.Trim(), StringComparison.OrdinalIgnoreCase))
                { found = u; break; }
            }

            if (found != null && found.Authenticate(password))
            {
                CurrentUser = found;
                return true;
            }
            return false;
        }

        public void Logout() { CurrentUser = null; }

        public void AddCategory(string name, string description)
        {
            foreach (var c in _categories)
                if (c.Name.Equals(name != null ? name.Trim() : "", StringComparison.OrdinalIgnoreCase))
                    throw new InvalidOperationException($"Category '{name}' already exists.");

            _categories.Add(new Category(name, description));
        }

        public List<Category> GetAllCategories() => new List<Category>(_categories);

        public Category FindCategoryById(int id)
        {
            foreach (var c in _categories)
                if (c.Id == id) return c;
            return null;
        }


        public void AddSupplier(string name, string contact, string phone, string email)
        {
            foreach (var s in _suppliers)
                if (s.Name.Equals(name != null ? name.Trim() : "", StringComparison.OrdinalIgnoreCase))
                    throw new InvalidOperationException($"Supplier '{name}' already exists.");

            _suppliers.Add(new Supplier(name, contact, phone, email));
        }

        public List<Supplier> GetAllSuppliers() => new List<Supplier>(_suppliers);

        public Supplier FindSupplierById(int id)
        {
            foreach (var s in _suppliers)
                if (s.Id == id) return s;
            return null;
        }

        public void AddProduct(string name, string description, decimal price, int stock,
                               int categoryId, int supplierId, int lowStockThreshold)
        {
            if (FindCategoryById(categoryId) == null)
                throw new ArgumentException($"Category ID {categoryId} does not exist.");
            if (FindSupplierById(supplierId) == null)
                throw new ArgumentException($"Supplier ID {supplierId} does not exist.");

            foreach (var p in _products)
                if (p.Name.Equals(name != null ? name.Trim() : "", StringComparison.OrdinalIgnoreCase))
                    throw new InvalidOperationException($"Product '{name}' already exists.");

            var product = new Product(name, description, price, stock,
                                      categoryId, supplierId, lowStockThreshold);
            _products.Add(product);

            LogTransaction(TransactionType.ProductAdded, product, stock, 0, stock,
                           "Product created with initial stock.");
        }

        public List<Product> GetAllProducts() => new List<Product>(_products);

        public Product FindProductById(int id)
        {
            foreach (var p in _products)
                if (p.Id == id) return p;
            return null;
        }

        public List<Product> SearchProducts(string keyword)
        {
            if (string.IsNullOrWhiteSpace(keyword))
                throw new ArgumentException("Search keyword cannot be empty.");

            keyword = keyword.Trim().ToLower();
            var results = new List<Product>();
            foreach (var p in _products)
            {
                if (p.Name.ToLower().Contains(keyword) ||
                    p.Description.ToLower().Contains(keyword))
                    results.Add(p);
            }
            return results;
        }

        public void UpdateProduct(int id, string name, string description, decimal price,
                                  int categoryId, int supplierId, int lowStockThreshold)
        {
            var product = FindProductById(id);
            if (product == null)
                throw new KeyNotFoundException($"No product found with ID {id}.");

            if (FindCategoryById(categoryId) == null)
                throw new ArgumentException($"Category ID {categoryId} does not exist.");
            if (FindSupplierById(supplierId) == null)
                throw new ArgumentException($"Supplier ID {supplierId} does not exist.");

            // Check duplicate name only if name is changing
            string trimmedName = name != null ? name.Trim() : "";
            if (!product.Name.Equals(trimmedName, StringComparison.OrdinalIgnoreCase))
                foreach (var p in _products)
                    if (p.Id != id && p.Name.Equals(trimmedName, StringComparison.OrdinalIgnoreCase))
                        throw new InvalidOperationException(
                            $"Another product named '{name}' already exists.");

            int stockSnapshot = product.Stock;
            product.Name = name;
            product.Description = description;
            product.Price = price;
            product.CategoryId = categoryId;
            product.SupplierId = supplierId;
            product.LowStockThreshold = lowStockThreshold;

            LogTransaction(TransactionType.ProductUpdated, product, 0,
                           stockSnapshot, stockSnapshot, "Product details updated.");
        }

        public void DeleteProduct(int id)
        {
            var product = FindProductById(id);
            if (product == null)
                throw new KeyNotFoundException($"No product found with ID {id}.");

            LogTransaction(TransactionType.ProductDeleted, product, 0,
                           product.Stock, 0, "Product removed from inventory.");
            _products.Remove(product);
        }

        public void RestockProduct(int id, int quantity, string notes)
        {
            if (quantity <= 0)
                throw new ArgumentException("Restock quantity must be greater than zero.");

            var product = FindProductById(id);
            if (product == null)
                throw new KeyNotFoundException($"No product found with ID {id}.");

            int before = product.Stock;
            product.Stock += quantity;
            LogTransaction(TransactionType.Restock, product, quantity, before, product.Stock, notes);
        }

        public void DeductStock(int id, int quantity, string notes)
        {
            if (quantity <= 0)
                throw new ArgumentException("Deduction quantity must be greater than zero.");

            var product = FindProductById(id);
            if (product == null)
                throw new KeyNotFoundException($"No product found with ID {id}.");

            if (quantity > product.Stock)
                throw new InvalidOperationException(
                    $"Insufficient stock. Available: {product.Stock}, Requested: {quantity}.");

            int before = product.Stock;
            product.Stock -= quantity;
            LogTransaction(TransactionType.Deduction, product, -quantity, before, product.Stock, notes);
        }

        public List<Product> GetLowStockProducts()
        {
            var result = new List<Product>();
            foreach (var p in _products)
                if (p.IsLowStock()) result.Add(p);
            return result;
        }

        public decimal ComputeTotalInventoryValue()
        {
            decimal total = 0m;
            foreach (var p in _products) total += p.TotalValue;
            return total;
        }

        public List<TransactionRecord> GetAllTransactions() =>
            new List<TransactionRecord>(_transactions);

        private void LogTransaction(TransactionType type, Product product,
                                    int qtyChanged, int before, int after, string notes)
        {
            string actor = CurrentUser != null ? CurrentUser.Username : "system";
            _transactions.Add(new TransactionRecord(
                type, product.Id, product.Name,
                qtyChanged, before, after, actor, notes));
        }
    }
    
}
