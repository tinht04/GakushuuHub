using System;

namespace GakushūHub.Domain.Entities
{
    public class User
    {
        public Guid Id { get; set; }
        public string Username { get; set; } = string.Empty;
        public string FullName { get; set; } = string.Empty;

        public User()
        {
            Id = Guid.NewGuid();
        }
    }
}
