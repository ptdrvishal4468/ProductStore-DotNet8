using ProductStore.Application.DTOs;
using ProductStore.Application.Interfaces;
using ProductStore.Domain;
using BCrypt.Net; // For hashing
using System.Security.Claims;
using System.Text;
using System.IdentityModel.Tokens.Jwt;
using Microsoft.IdentityModel.Tokens;

namespace ProductStore.Infrastructure
{
    public class AuthService : IAuthService
    {
        private readonly ApplicationDbContext _context;
        // This key MUST be at least 16 characters long
        private const string SECRET_KEY = "this is my custom Secret key for auth";

        public AuthService(ApplicationDbContext context)
        {
            _context = context;
        }

        public User Register(UserDto request)
        {
            // 1. Hash the password
            string passwordHash = BCrypt.Net.BCrypt.HashPassword(request.Password);

            // 2. Create User
            var user = new User
            {
                Username = request.Username,
                PasswordHash = passwordHash
            };

            _context.Users.Add(user);
            _context.SaveChanges();

            return user;
        }

        public string? Login(UserDto request)
        {
            // 1. Find User
            var user = _context.Users.FirstOrDefault(u => u.Username == request.Username);
            if (user == null) return null; // User not found

            // 2. Verify Password
            if (!BCrypt.Net.BCrypt.Verify(request.Password, user.PasswordHash))
            {
                return null; // Wrong password
            }

            // 3. Create Token (The Badge)
            return CreateToken(user);
        }

        private string CreateToken(User user)
        {
            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.Name, user.Username),
                new Claim(ClaimTypes.Role, "Admin") // Giving everyone Admin role for now
            };

            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(SECRET_KEY));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256Signature);

            var token = new JwtSecurityToken(
                claims: claims,
                expires: DateTime.Now.AddDays(1),
                signingCredentials: creds
            );

            return new JwtSecurityTokenHandler().WriteToken(token);
        }
    }
}