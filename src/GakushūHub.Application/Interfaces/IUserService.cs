using System.Collections.Generic;
using GakushūHub.Application.DTOs;

namespace GakushūHub.Application.Interfaces
{
    public interface IUserService
    {
        IEnumerable<UserDto> GetAll();
    }
}
