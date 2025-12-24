using ProductStore.Application.DTOs;
using ProductStore.Domain;

namespace ProductStore.Application.Interfaces
{
    public interface IAuthService
    {
        // Returns the User object if successful
        User Register(UserDto request);

        // Returns the JWT Token string if successful, or null if failed
        string? Login(UserDto request);
    }
}