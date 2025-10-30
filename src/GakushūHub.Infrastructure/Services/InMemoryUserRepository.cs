using System;
using System.Collections.Generic;
using GakushūHub.Application.Interfaces;
using GakushūHub.Domain.Entities;

namespace GakushūHub.Infrastructure.Services
{
    // Simple in-memory repository for development / code-first workflows
    public class InMemoryUserRepository : IUserRepository
    {
        private readonly List<User> _users = new()
        {
            new User { Id = Guid.NewGuid(), Username = "alice", FullName = "Alice A." },
            new User { Id = Guid.NewGuid(), Username = "bob", FullName = "Bob B." },
            new User { Id = Guid.NewGuid(), Username = "carol", FullName = "Carol C." }
        };

        public IEnumerable<User> GetAll() => _users;
    }
}
