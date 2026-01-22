using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProiectParcari.Domain.Users
{
    public class User
    {
        public Guid Id { get; init; }
        public string Username { get; init; } = "";
        public string PasswordHash { get; init; } = "";
        public string Role { get; init; } = "";

        public User() { }
        public User(Guid id, string username, string passwordHash, string role)
        {
            Id = id;
            Username = username;
            PasswordHash = passwordHash;
            Role = role;
        }
    }
}
