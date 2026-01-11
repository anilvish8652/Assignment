using System;
using System.Collections.Generic;

namespace Petr.Models
{
    public class User
    {
        public Guid Id { get; set; }
        public string Username { get; set; }
        public string Email { get; set; }
        public string PasswordHash { get; set; }
        public DateTime CreatedAt { get; set; }
        public List<Role> Roles { get; set; }
    }
    public class CreateRoleRequest
    {
        public string Name { get; set; }
        public string Description { get; set; }
    }
    public class UpdateRoleRequest
    {
        public string Name { get; set; }
        public string Description { get; set; }
    }
    public class CreateUserRequest { 
        public string Username { get; set; } 
        public string Email { get; set; }  
        public string Password { get; set; } 
    }
    public class UpdateUserRequest { 
        public string Username { get; set; } 
        public string Email { get; set; } 
        public string? Password { get; set; } 
    }

}