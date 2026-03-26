using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InventoryManagementSystem
{
    public class Category
    {
        private static int _nextId = 1;

        public int Id { get; private set; }
        public string Name { get; set; }
        public string Description { get; set; }

        public Category(string name, string description)
        {
            if (string.IsNullOrWhiteSpace(name))
                throw new ArgumentException("Category name cannot be empty.");

            Id = _nextId++;
            Name = name.Trim();
            Description = description != null ? description.Trim() : string.Empty;
        }

        public string GetSummary() => $"[{Id:D3}] {Name,-20} | {Description}";

        public override string ToString() => GetSummary();
    }
}