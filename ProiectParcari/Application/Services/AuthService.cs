using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;

using ProiectParcari.Domain.Users;


namespace ProiectParcari.Application.Services
{
    public sealed class AuthService
    {
        public readonly List<User> _users;
        private readonly ILogger<AuthService> _logger;
        
        public AuthService(List<User> users, ILogger<AuthService> logger)
        {
            _users = users;
            _logger = logger;
        }

        public User? Authenticate(string username, string passwordHash)
        {
            _logger.LogInformation("Incercare de autentificare pentru: {Username}", username);
            
            var user = _users.FirstOrDefault(u => 
                u.Username.Equals(username, StringComparison.OrdinalIgnoreCase) &&
                u.PasswordHash == passwordHash);
            
            if (user != null)
                _logger.LogInformation("Autentificare reusita: {Username}, Rol: {Role}", username, user.Role);
            else
                _logger.LogWarning("Autentificare esuata pentru: {Username}", username);
            
            return user;
        }
    }
}