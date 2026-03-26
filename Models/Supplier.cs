using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InventoryManagementSystem
{
    public class Supplier
    {
        private static int _nextId = 1;

        private string _phone;
        private string _email;

        public int Id { get; private set; }
        public string Name { get; set; }
        public string ContactPerson { get; set; }

        public string Phone
        {
            get => _phone;
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Phone number cannot be empty.");
                _phone = value.Trim();
            }
        }

        public string Email
        {
            get => _email;
            set
            {
                if (string.IsNullOrWhiteSpace(value) || !value.Contains('@'))
                    throw new ArgumentException("Email must contain '@'.");
                _email = value.Trim();
            }
        }

        public Supplier(string name, string contactPerson, string phone, string email)
        {
            if (string.IsNullOrWhiteSpace(name))
                throw new ArgumentException("Supplier name cannot be empty.");

            Id = _nextId++;
            Name = name.Trim();
            ContactPerson = contactPerson != null ? contactPerson.Trim() : "N/A";
            Phone = phone;
            Email = email;
        }

        public string GetSummary() =>
            $"[{Id:D3}] {Name,-22} | {ContactPerson,-18} | {Phone,-14} | {Email}";

        public override string ToString() => GetSummary();
    }
}
