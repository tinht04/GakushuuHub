using System.Collections.Generic;
using GakushūHub.Domain.Entities;

namespace GakushūHub.Application.Interfaces
{
    public interface IUserRepository
    {
        IEnumerable<User> GetAll();
    }
}
