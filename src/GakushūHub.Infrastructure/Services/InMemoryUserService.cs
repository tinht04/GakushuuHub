using System;
using System.Collections.Generic;
using GakushūHub.Application.DTOs;
using GakushūHub.Application.Interfaces;

namespace GakushūHub.Infrastructure.Services
{
    // Simple in-memory implementation of IUserService for demo and wiring purposes
    public class InMemoryUserService : IUserService
    {
        private readonly List<UserDto> _users = new()
        {
            new UserDto(Guid.NewGuid(), "alice", "Alice A."),
            new UserDto(Guid.NewGuid(), "bob", "Bob B."),
            new UserDto(Guid.NewGuid(), "carol", "Carol C.")
        };

        public IEnumerable<UserDto> GetAll() => _users;
    }
}
