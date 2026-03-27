using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace InventoryManagementSystem
{
    public class Application
    {
        private readonly InventoryManager _mgr = new InventoryManager();

        public void Run()
        {
            try
            {
                ShowBanner();

                if (!RunLoginScreen())
                {
                    UI.Err("Access denied. Exiting.");
                    return;
                }

                bool running = true;
                while (running)
                    running = RunMainMenu();

                Console.Clear();
                UI.Header("Session Ended -- Goodbye!");
                Console.WriteLine();
            }
            catch (Exception ex)
            {
                UI.Err("Unhandled error: " + ex.Message);
            }
        }

        private static void ShowBanner()
        {
            Console.Clear();
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine();
            Console.WriteLine("  +======================================================+");
            Console.WriteLine("  |   INVENTORY MANAGEMENT SYSTEM  v2.0                 |");
            Console.WriteLine("  |   CLI-Based  |  OOP  |  C# Console Application      |");
            Console.WriteLine("  +======================================================+");
            Console.ResetColor();
        }

        private bool RunLoginScreen()
        {
            const int MAX_ATTEMPTS = 3;

            for (int attempt = 1; attempt <= MAX_ATTEMPTS; attempt++)
            {
                Console.Clear();
                UI.Header("Login  (Attempt " + attempt + " of " + MAX_ATTEMPTS + ")");
                UI.Line("Default admin : admin / admin123");
                UI.Line("Default staff : staff / staff123");
                Console.WriteLine();

                try
                {
                    string username = UI.ReadRequired("Username");
                    string password = UI.ReadPassword("Password");

                    if (_mgr.Login(username, password))
                    {
                        UI.OK("Welcome, " + _mgr.CurrentUser.FullName +
                              "!  Role: " + _mgr.CurrentUser.Role);
                        UI.PressAnyKey();
                        return true;
                    }

                    UI.Err("Incorrect username or password.");
                }
                catch (ArgumentException ex)
                {
                    UI.Err(ex.Message);
                }
            }
            return false;
        }
        private bool RunMainMenu()
        {
            Console.Clear();
            UI.Header("Main Menu  |  " + _mgr.CurrentUser.FullName +
                      "  [" + _mgr.CurrentUser.Role + "]");
            UI.MenuOpt("1", "Category Management");
            UI.MenuOpt("2", "Supplier Management");
            UI.MenuOpt("3", "Product Management");
            UI.MenuOpt("4", "Stock Operations");
            UI.MenuOpt("5", "Reports & Analytics");
            UI.MenuOpt("0", "Logout");
            Console.WriteLine();

            string choice = UI.Read("Select option");
            switch (choice)
            {
                case "1": RunCategoryMenu(); break;
                case "2": RunSupplierMenu(); break;
                case "3": RunProductMenu(); break;
                case "4": RunStockMenu(); break;
                case "5": RunReportsMenu(); break;
                case "0": return false;
                default:
                    UI.Warn("Invalid option. Please choose from the menu.");
                    UI.PressAnyKey();
                    break;
            }
            return true;
        }

        private void RunCategoryMenu()
        {
            bool back = false;
            while (!back)
            {
                Console.Clear();
                UI.Header("Category Management");
                UI.MenuOpt("1", "View All Categories");
                UI.MenuOpt("2", "Add New Category");
                UI.MenuOpt("0", "Back to Main Menu");
                Console.WriteLine();

                switch (UI.Read("Select option"))
                {
                    case "1": ShowAllCategories(); break;
                    case "2": DoAddCategory(); break;
                    case "0": back = true; break;
                    default:
                        UI.Warn("Invalid option.");
                        UI.PressAnyKey();
                        break;
                }
            }
        }

        private void ShowAllCategories()
        {
            Console.Clear();
            UI.Header("All Categories");
            var cats = _mgr.GetAllCategories();

            if (cats.Count == 0)
            {
                UI.Warn("No categories have been added yet.");
            }
            else
            {
                UI.Divider();
                UI.Line(PadRight("ID", 6) + PadRight("Name", 24) + "Description");
                UI.Divider();
                foreach (var c in cats)
                    UI.Line("[" + c.Id.ToString("D3") + "]  " +
                            PadRight(c.Name, 22) + "  " + c.Description);
                UI.Divider();
                UI.Line("Total: " + cats.Count + " categor" + (cats.Count == 1 ? "y" : "ies") + ".");
            }
            UI.PressAnyKey();
        }

        private void DoAddCategory()
        {
            Console.Clear();
            UI.Header("Add New Category");
            try
            {
                string name = UI.ReadRequired("Category Name");
                string desc = UI.Read("Description (optional)");

                _mgr.AddCategory(name, desc);
                UI.OK("Category '" + name + "' added successfully.");
            }
            catch (ArgumentException ex) { UI.Err(ex.Message); }
            catch (InvalidOperationException ex) { UI.Err(ex.Message); }
            catch (Exception ex) { UI.Err("Unexpected error: " + ex.Message); }
            UI.PressAnyKey();
        }

        private void RunSupplierMenu()
        {
            bool back = false;
            while (!back)
            {
                Console.Clear();
                UI.Header("Supplier Management");
                UI.MenuOpt("1", "View All Suppliers");
                UI.MenuOpt("2", "Add New Supplier");
                UI.MenuOpt("0", "Back to Main Menu");
                Console.WriteLine();

                switch (UI.Read("Select option"))
                {
                    case "1": ShowAllSuppliers(); break;
                    case "2": DoAddSupplier(); break;
                    case "0": back = true; break;
                    default:
                        UI.Warn("Invalid option.");
                        UI.PressAnyKey();
                        break;
                }
            }
        }

        private void ShowAllSuppliers()
        {
            Console.Clear();
            UI.Header("All Suppliers");
            var sups = _mgr.GetAllSuppliers();

            if (sups.Count == 0)
            {
                UI.Warn("No suppliers have been added yet.");
            }
            else
            {
                UI.Divider();
                UI.Line(PadRight("ID", 6) + PadRight("Name", 24) +
                        PadRight("Contact", 20) + PadRight("Phone", 16) + "Email");
                UI.Divider();
                foreach (var s in sups)
                    UI.Line("[" + s.Id.ToString("D3") + "]  " +
                            PadRight(s.Name, 22) + "  " +
                            PadRight(s.ContactPerson, 18) + "  " +
                            PadRight(s.Phone, 14) + "  " + s.Email);
                UI.Divider();
                UI.Line("Total: " + sups.Count + " supplier" + (sups.Count == 1 ? "" : "s") + ".");
            }
            UI.PressAnyKey();
        }

        private void DoAddSupplier()
        {
            Console.Clear();
            UI.Header("Add New Supplier");
            try
            {
                string name = UI.ReadRequired("Supplier Name");
                string contact = UI.ReadRequired("Contact Person");
                string phone = UI.ReadRequired("Phone Number");
                string email = UI.ReadRequired("Email Address");

                _mgr.AddSupplier(name, contact, phone, email);
                UI.OK("Supplier '" + name + "' added successfully.");
            }
            catch (ArgumentException ex) { UI.Err(ex.Message); }
            catch (InvalidOperationException ex) { UI.Err(ex.Message); }
            catch (Exception ex) { UI.Err("Unexpected error: " + ex.Message); }
            UI.PressAnyKey();
        }

        private void RunProductMenu()
        {
            bool back = false;
            while (!back)
            {
                Console.Clear();
                UI.Header("Product Management");
                UI.MenuOpt("1", "View All Products");
                UI.MenuOpt("2", "Add New Product");
                UI.MenuOpt("3", "Search Products");
                UI.MenuOpt("4", "Update Product");
                UI.MenuOpt("5", "Delete Product");
                UI.MenuOpt("0", "Back to Main Menu");
                Console.WriteLine();

                switch (UI.Read("Select option"))
                {
                    case "1": ShowAllProducts(null); break;
                    case "2": DoAddProduct(); break;
                    case "3": DoSearchProducts(); break;
                    case "4": DoUpdateProduct(); break;
                    case "5": DoDeleteProduct(); break;
                    case "0": back = true; break;
                    default:
                        UI.Warn("Invalid option.");
                        UI.PressAnyKey();
                        break;
                }
            }
        }

        private void ShowAllProducts(List<Product> subset)
        {
            Console.Clear();
            UI.Header("Product List");

            List<Product> products = subset ?? _mgr.GetAllProducts();
            if (products.Count == 0)
            {
                UI.Warn("No products found.");
                UI.PressAnyKey();
                return;
            }

            UI.Divider();
            UI.Line(PadRight("ID", 6) + PadRight("Name", 24) + PadRight("Category", 17) +
                    PadRight("Price", 11) + PadRight("Stock", 7) + PadRight("Status", 7) +
                    PadRight("Total Value", 14) + "Supplier");
            UI.Divider();

            foreach (var p in products)
            {
                Category cat = _mgr.FindCategoryById(p.CategoryId);
                Supplier sup = _mgr.FindSupplierById(p.SupplierId);
                string catName = cat != null ? cat.Name : "?";
                string supName = sup != null ? sup.Name : "?";

                if (p.IsLowStock())
                    Console.ForegroundColor = ConsoleColor.Yellow;

                Console.WriteLine("        [" + p.Id.ToString("D3") + "]  " +
                    PadRight(p.Name, 22) + "  " +
                    PadRight(catName, 15) + "  " +
                    p.Price.ToString("N2").PadLeft(9) + "  " +
                    p.Stock.ToString().PadLeft(5) + "  " +
                    PadRight(p.GetStatusLabel(), 5) + "  " +
                    p.TotalValue.ToString("N2").PadLeft(12) + "  " +
                    supName);

                Console.ResetColor();
            }

            UI.Divider();
            decimal grandTotal = 0;
            foreach (var p in products) grandTotal += p.TotalValue;
            UI.Line(PadRight("Total products:", 32) + products.Count);
            UI.Line(PadRight("Combined value:", 32) + grandTotal.ToString("N2"));
            UI.Divider();
            UI.PressAnyKey();
        }

        private void DoAddProduct()
        {
            Console.Clear();
            UI.Header("Add New Product");

            try
            {
                PrintCategorySupplierReference();

                string name = UI.ReadRequired("Product Name");
                string desc = UI.Read("Description");
                decimal price = UI.ReadDecimal("Unit Price (PHP)", 0m);
                int stock = UI.ReadInt("Initial Stock Quantity", 0);
                int catId = UI.ReadInt("Category ID", 1);
                int supId = UI.ReadInt("Supplier ID", 1);
                int threshold = UI.ReadInt("Low-Stock Alert Threshold", 0);

                _mgr.AddProduct(name, desc, price, stock, catId, supId, threshold);
                UI.OK("Product '" + name + "' has been added to the inventory.");
            }
            catch (ArgumentException ex) { UI.Err(ex.Message); }
            catch (InvalidOperationException ex) { UI.Err(ex.Message); }
            catch (Exception ex) { UI.Err("Unexpected error: " + ex.Message); }

            UI.PressAnyKey();
        }

        private void DoSearchProducts()
        {
            Console.Clear();
            UI.Header("Search Products");

            try
            {
                string keyword = UI.ReadRequired("Enter search keyword");
                var results = _mgr.SearchProducts(keyword);

                Console.WriteLine();
                UI.Line("Search results for \"" + keyword + "\": " + results.Count + " match(es) found.");
                ShowAllProducts(results);
            }
            catch (ArgumentException ex) { UI.Err(ex.Message); UI.PressAnyKey(); }
            catch (Exception ex) { UI.Err("Unexpected error: " + ex.Message); UI.PressAnyKey(); }
        }

        private void DoUpdateProduct()
        {
            Console.Clear();
            UI.Header("Update Product");

            try
            {
                ShowAllProducts(null);

                int id = UI.ReadInt("Enter Product ID to update", 1);
                var existing = _mgr.FindProductById(id);
                if (existing == null)
                    throw new KeyNotFoundException("Product with ID " + id + " was not found.");

                UI.SubHeader("Editing: [" + existing.Id.ToString("D3") + "] " + existing.Name);
                UI.Line("(Press Enter to keep the current value)");
                Console.WriteLine();
                PrintCategorySupplierReference();

                string name = UI.Read("Name [" + existing.Name + "]");
                if (string.IsNullOrWhiteSpace(name)) name = existing.Name;

                string desc = UI.Read("Description [" + existing.Description + "]");
                if (string.IsNullOrWhiteSpace(desc)) desc = existing.Description;

                string priceRaw = UI.Read("Price [" + existing.Price.ToString("N2") + "]");
                decimal price = string.IsNullOrWhiteSpace(priceRaw)
                    ? existing.Price
                    : ParseDecimalOrThrow(priceRaw, "Price");

                string catRaw = UI.Read("Category ID [" + existing.CategoryId + "]");
                int catId = string.IsNullOrWhiteSpace(catRaw)
                    ? existing.CategoryId
                    : ParseIntOrThrow(catRaw, "Category ID");

                string supRaw = UI.Read("Supplier ID [" + existing.SupplierId + "]");
                int supId = string.IsNullOrWhiteSpace(supRaw)
                    ? existing.SupplierId
                    : ParseIntOrThrow(supRaw, "Supplier ID");

                string thrRaw = UI.Read("Low-Stock Threshold [" + existing.LowStockThreshold + "]");
                int threshold = string.IsNullOrWhiteSpace(thrRaw)
                    ? existing.LowStockThreshold
                    : ParseIntOrThrow(thrRaw, "Threshold");

                _mgr.UpdateProduct(id, name, desc, price, catId, supId, threshold);
                UI.OK("Product updated successfully.");
            }
            catch (ArgumentException ex) { UI.Err(ex.Message); }
            catch (KeyNotFoundException ex) { UI.Err(ex.Message); }
            catch (InvalidOperationException ex) { UI.Err(ex.Message); }
            catch (Exception ex) { UI.Err("Unexpected error: " + ex.Message); }

            UI.PressAnyKey();
        }

        private void DoDeleteProduct()
        {
            Console.Clear();
            UI.Header("Delete Product");

            try
            {
                ShowAllProducts(null);

                int id = UI.ReadInt("Enter Product ID to delete", 1);
                var p = _mgr.FindProductById(id);
                if (p == null)
                    throw new KeyNotFoundException("Product with ID " + id + " was not found.");

                UI.Line("You are about to delete:  [" + p.Id.ToString("D3") + "] " +
                        p.Name + "  (Stock: " + p.Stock + ")");

                if (UI.Confirm("Are you sure? This action cannot be undone"))
                {
                    _mgr.DeleteProduct(id);
                    UI.OK("Product '" + p.Name + "' has been deleted.");
                }
                else
                {
                    UI.Line("Deletion cancelled.");
                }
            }
            catch (ArgumentException ex) { UI.Err(ex.Message); }
            catch (KeyNotFoundException ex) { UI.Err(ex.Message); }
            catch (Exception ex) { UI.Err("Unexpected error: " + ex.Message); }

            UI.PressAnyKey();
        }

        private void RunStockMenu()
        {
            bool back = false;
            while (!back)
            {
                Console.Clear();
                UI.Header("Stock Operations");
                UI.MenuOpt("1", "Restock a Product");
                UI.MenuOpt("2", "Deduct Stock from a Product");
                UI.MenuOpt("0", "Back to Main Menu");
                Console.WriteLine();

                switch (UI.Read("Select option"))
                {
                    case "1": DoRestock(); break;
                    case "2": DoDeductStock(); break;
                    case "0": back = true; break;
                    default:
                        UI.Warn("Invalid option.");
                        UI.PressAnyKey();
                        break;
                }
            }
        }

        private void DoRestock()
        {
            Console.Clear();
            UI.Header("Restock Product");

            try
            {
                ShowAllProducts(null);

                int id = UI.ReadInt("Product ID to restock", 1);
                int qty = UI.ReadInt("Quantity to add", 1);
                string notes = UI.Read("Notes / Reason (optional)");

                _mgr.RestockProduct(id, qty, notes);

                var p = _mgr.FindProductById(id);
                UI.OK("Restock successful. '" + p.Name + "' -- New stock: " + p.Stock);

                if (p.IsLowStock())
                    UI.Warn("Note: '" + p.Name + "' is still below threshold (" +
                            p.LowStockThreshold + ").");
            }
            catch (ArgumentException ex) { UI.Err(ex.Message); }
            catch (KeyNotFoundException ex) { UI.Err(ex.Message); }
            catch (Exception ex) { UI.Err("Unexpected error: " + ex.Message); }

            UI.PressAnyKey();
        }

        private void DoDeductStock()
        {
            Console.Clear();
            UI.Header("Deduct Stock");

            try
            {
                ShowAllProducts(null);

                int id = UI.ReadInt("Product ID to deduct from", 1);
                int qty = UI.ReadInt("Quantity to deduct", 1);
                string notes = UI.Read("Notes / Reason (optional)");

                _mgr.DeductStock(id, qty, notes);

                var p = _mgr.FindProductById(id);
                UI.OK("Deducted " + qty + " unit(s) from '" + p.Name +
                      "'. Remaining: " + p.Stock);

                if (p.IsLowStock())
                    UI.Warn("ALERT: '" + p.Name + "' is now LOW STOCK (" +
                            p.Stock + " left, threshold: " + p.LowStockThreshold + ")!");
            }
            catch (ArgumentException ex) { UI.Err(ex.Message); }
            catch (KeyNotFoundException ex) { UI.Err(ex.Message); }
            catch (InvalidOperationException ex) { UI.Err(ex.Message); }
            catch (Exception ex) { UI.Err("Unexpected error: " + ex.Message); }

            UI.PressAnyKey();
        }


        private void RunReportsMenu()
        {
            bool back = false;
            while (!back)
            {
                Console.Clear();
                UI.Header("Reports & Analytics");
                UI.MenuOpt("1", "Transaction History");
                UI.MenuOpt("2", "Low-Stock Items");
                UI.MenuOpt("3", "Total Inventory Value");
                UI.MenuOpt("0", "Back to Main Menu");
                Console.WriteLine();

                switch (UI.Read("Select option"))
                {
                    case "1": ShowTransactionHistory(); break;
                    case "2": ShowLowStockItems(); break;
                    case "3": ShowInventoryValue(); break;
                    case "0": back = true; break;
                    default:
                        UI.Warn("Invalid option.");
                        UI.PressAnyKey();
                        break;
                }
            }
        }

        private void ShowTransactionHistory()
        {
            Console.Clear();
            UI.Header("Transaction History");

            try
            {
                var txns = _mgr.GetAllTransactions();

                if (txns.Count == 0)
                {
                    UI.Warn("No transactions have been recorded yet.");
                    UI.PressAnyKey();
                    return;
                }

                UI.Divider();
                UI.Line(PadRight("#", 7) + PadRight("Date & Time", 14) +
                        PadRight("Type", 17) + PadRight("Product", 24) +
                        PadRight("Qty", 7) + PadRight("Before", 8) +
                        PadRight("After", 7) + "By");
                UI.Divider();

                foreach (var t in txns)
                {

                    switch (t.Type)
                    {
                        case TransactionType.Restock:
                            Console.ForegroundColor = ConsoleColor.Green; break;
                        case TransactionType.Deduction:
                            Console.ForegroundColor = ConsoleColor.Yellow; break;
                        case TransactionType.ProductDeleted:
                            Console.ForegroundColor = ConsoleColor.Red; break;
                        default:
                            Console.ForegroundColor = ConsoleColor.White; break;
                    }

                    string qty = t.QuantityChanged == 0
                        ? " N/A "
                        : (t.QuantityChanged > 0
                            ? "+" + t.QuantityChanged
                            : t.QuantityChanged.ToString()).PadLeft(5);

                    Console.WriteLine("  #" + t.Id.ToString("D4") + "  " +
                        t.Timestamp.ToString("MM-dd HH:mm") + "  " +
                        PadRight(t.Type.ToString(), 16) + "  " +
                        PadRight(t.ProductName, 22) + "  " +
                        qty + "  " +
                        t.StockBefore.ToString().PadLeft(5) + "  " +
                        t.StockAfter.ToString().PadLeft(5) + "  " +
                        t.PerformedBy);

                    Console.ResetColor();

                    if (!string.IsNullOrWhiteSpace(t.Notes))
                        UI.Line("             Note: " + t.Notes);
                }

                UI.Divider();
                UI.Line("Total transactions recorded: " + txns.Count);

                int restocks = 0, deductions = 0, adds = 0, updates = 0, deletes = 0;
                foreach (var t in txns)
                {
                    switch (t.Type)
                    {
                        case TransactionType.Restock: restocks++; break;
                        case TransactionType.Deduction: deductions++; break;
                        case TransactionType.ProductAdded: adds++; break;
                        case TransactionType.ProductUpdated: updates++; break;
                        case TransactionType.ProductDeleted: deletes++; break;
                    }
                }
                UI.Line("  Restocks: " + restocks + "   Deductions: " + deductions +
                        "   Added: " + adds + "   Updated: " + updates +
                        "   Deleted: " + deletes);
            }
            catch (Exception ex)
            {
                UI.Err("Could not load transaction history: " + ex.Message);
            }

            UI.PressAnyKey();
        }

        // ── C2 — Low-Stock Items ─────────────────────────────────────
        private void ShowLowStockItems()
        {
            Console.Clear();
            UI.Header("Low-Stock Alert Report");

            try
            {
                var lowItems = _mgr.GetLowStockProducts();

                if (lowItems.Count == 0)
                {
                    UI.OK("All products are adequately stocked. No action needed.");
                    UI.PressAnyKey();
                    return;
                }

                UI.Warn(lowItems.Count + " product(s) are at or below their low-stock threshold:");
                UI.Divider();
                UI.Line(PadRight("ID", 6) + PadRight("Product Name", 26) +
                        PadRight("Category", 17) + PadRight("Stock", 7) +
                        PadRight("Threshold", 11) + "Supplier");
                UI.Divider();

                int outOfStock = 0;
                foreach (var p in lowItems)
                {
                    Category cat = _mgr.FindCategoryById(p.CategoryId);
                    Supplier sup = _mgr.FindSupplierById(p.SupplierId);

                    if (p.Stock == 0)
                    {
                        Console.ForegroundColor = ConsoleColor.Red;
                        outOfStock++;
                    }
                    else
                    {
                        Console.ForegroundColor = ConsoleColor.Yellow;
                    }

                    Console.WriteLine("        [" + p.Id.ToString("D3") + "]  " +
                        PadRight(p.Name, 24) + "  " +
                        PadRight(cat != null ? cat.Name : "?", 15) + "  " +
                        p.Stock.ToString().PadLeft(5) + "  " +
                        p.LowStockThreshold.ToString().PadLeft(9) + "  " +
                        (sup != null ? sup.Name : "?"));
                    Console.ResetColor();
                }

                UI.Divider();
                if (outOfStock > 0)
                    UI.Err(outOfStock + " product(s) are completely OUT OF STOCK!");
                UI.Line("Action recommended: restock items marked in yellow/red.");
            }
            catch (Exception ex)
            {
                UI.Err("Could not generate report: " + ex.Message);
            }

            UI.PressAnyKey();
        }

        private void ShowInventoryValue()
        {
            Console.Clear();
            UI.Header("Total Inventory Value Report");

            try
            {
                var products = _mgr.GetAllProducts();

                if (products.Count == 0)
                {
                    UI.Warn("No products in inventory.");
                    UI.PressAnyKey();
                    return;
                }

                UI.Divider();
                UI.Line(PadRight("Product", 27) + PadRight("Unit Price", 12) +
                        PadRight("Stock", 8) + "Total Value");
                UI.Divider();

                decimal grandTotal = 0m;
                foreach (var p in products)
                {
                    grandTotal += p.TotalValue;
                    UI.Line(PadRight(p.Name, 27) + "  " +
                            p.Price.ToString("N2").PadLeft(10) + "  " +
                            p.Stock.ToString().PadLeft(6) + "  " +
                            p.TotalValue.ToString("N2").PadLeft(14));
                }

                UI.Divider();
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine("  " + PadRight("GRAND TOTAL INVENTORY VALUE", 46) +
                                  grandTotal.ToString("N2").PadLeft(14));
                Console.ResetColor();
                UI.Divider();
                UI.Line("Products counted : " + products.Count);
                UI.Line("Computed on      : " + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"));
            }
            catch (Exception ex)
            {
                UI.Err("Could not compute inventory value: " + ex.Message);
            }

            UI.PressAnyKey();
        }

        private void PrintCategorySupplierReference()
        {
            Console.ForegroundColor = ConsoleColor.DarkGray;

            var cats = _mgr.GetAllCategories();
            var sups = _mgr.GetAllSuppliers();

            Console.WriteLine("  Available Categories:");
            if (cats.Count == 0)
                Console.WriteLine("    (none -- add a category first)");
            else
                foreach (var c in cats)
                    Console.WriteLine("    [" + c.Id.ToString("D3") + "] " + c.Name);

            Console.WriteLine("  Available Suppliers:");
            if (sups.Count == 0)
                Console.WriteLine("    (none -- add a supplier first)");
            else
                foreach (var s in sups)
                    Console.WriteLine("    [" + s.Id.ToString("D3") + "] " + s.Name);

            Console.ResetColor();
            Console.WriteLine();
        }

        private static decimal ParseDecimalOrThrow(string raw, string fieldName)
        {
            decimal val;
            if (!decimal.TryParse(raw, out val) || val < 0)
                throw new ArgumentException(fieldName + " must be a valid non-negative number.");
            return val;
        }

        private static int ParseIntOrThrow(string raw, string fieldName)
        {
            int val;
            if (!int.TryParse(raw, out val) || val < 1)
                throw new ArgumentException(fieldName + " must be a valid positive integer.");
            return val;
        }

        private static string PadRight(string s, int width)
        {
            if (s == null) s = "";
            return s.Length >= width ? s.Substring(0, width) : s.PadRight(width);
        }
    }
}
