using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using ProductManagement.Application.DTO_s.Products;
using ProductManagement.Application.DTO_s.User;
using ProductManagement.Application.Interface;
using ProductManagement.Domain.Entities;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace ProductManagement.Application.Services
{
    public class AuthService
    {

        private readonly IUserRepository _userRepository;
        private readonly IConfiguration _config;

        public AuthService(IUserRepository userRepository, IConfiguration config)
        {
            _userRepository = userRepository;
            _config = config;
        }

        // GET ALL users 
        public async Task<List<UserResponseDto>> GetAllUsers()
        {
            var users = await _userRepository.GetAllUsersAsync();

            if (users == null || !users.Any())
            {
                return new List<UserResponseDto>();
            }

            var response = users.Select(user => new UserResponseDto
            {
                Id = user.Id,
                Username = user.Username,
                Email = user.Email,
                createdAt = user.createdAt,
            }).ToList();

            return response;

        }

        public async Task<int> RegisterAsync(RegisterUserDto dto)
        {
            // check if email already exists
            var existingUserEmail = await _userRepository.GetByEmailAsync(dto.Email);


            if (existingUserEmail != null)
            {
                throw new ArgumentException("Email already registered", nameof(existingUserEmail));
            }
                

            // hash password
            var hashedPassword = BCrypt.Net.BCrypt.HashPassword(dto.Password);

            // create user entity
            var user = new User(dto.Username, dto.Email, hashedPassword);

            return await _userRepository.AddUserAsync(user);
        }

        public async Task<string> LoginAsync(UserLoginDto dto)
        {
            var user = await _userRepository.GetByEmailAsync(dto.Email);

            if (user == null)
            {
                throw new Exception("Invalid email or password");
            }

            bool passwordOk = BCrypt.Net.BCrypt.Verify(dto.Password, user.Password);

            if (!passwordOk)
            {
                throw new Exception("Invalid email or password");
            }

            return GenerateToken(user);
        }

        private string GenerateToken(User user)
        {
            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_config["Jwt:Key"]));
            var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var claims = new[]
            {
            new Claim("Email", user.Email),
            new Claim("Username", user.Username)
            };

            var token = new JwtSecurityToken(
                issuer: _config["Jwt:Issuer"],
                audience: _config["Jwt:Audience"],
                claims: claims,
                expires: DateTime.UtcNow.AddHours(2),
                signingCredentials: credentials
            );

            return new JwtSecurityTokenHandler().WriteToken(token);
        }
    }
}
