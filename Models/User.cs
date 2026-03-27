using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InventoryManagementSystem
{
    public enum UserRole { Admin, Staff }

    public class User
    {
        private static int _nextId = 1;

        private readonly string _passwordHash;

        public int Id { get; private set; }
        public string Username { get; private set; }
        public string FullName { get; set; }
        public UserRole Role { get; private set; }

        public User(string username, string password, string fullName, UserRole role)
        {
            if (string.IsNullOrWhiteSpace(username))
                throw new ArgumentException("Username cannot be empty.");
            if (string.IsNullOrWhiteSpace(password) || password.Length < 4)
                throw new ArgumentException("Password must be at least 4 characters.");

            Id = _nextId++;
            Username = username.Trim();
            FullName = fullName != null ? fullName.Trim() : username;
            Role = role;
            _passwordHash = ComputeHash(password);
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

        public bool Authenticate(string password) =>
            _passwordHash == ComputeHash(password);

        public string GetSummary() =>
            $"[{Id:D3}] {Username,-15} | {FullName,-25} | Role: {Role}";

        public override string ToString() => GetSummary();
    }
}