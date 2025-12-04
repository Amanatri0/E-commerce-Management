using Microsoft.AspNetCore.Mvc;
using ProductManagement.Application.DTO_s.User;
using ProductManagement.Application.Interface;
using ProductManagement.Application.Services;

namespace ProductManagement.API.Controllers
{

    [ApiController]
    [Route("api/auth")]
    public class AuthController : ControllerBase
    {

        private readonly AuthService _authService;
        private readonly IUserRepository _userRepository;

        
        public AuthController(AuthService authService, IUserRepository userRepository)
        {
            _authService = authService;
            _userRepository = userRepository;
        }


        [HttpGet("all")]
        public async Task<IActionResult> GetAllUsers()
        {
            try
            {
                var users = await _authService.GetAllUsers();

                Console.WriteLine(users);
                if (users == null || !users.Any() )
                {
                    return NotFound("No products found.");
                };

                return Ok(new
                {
                    message = "User Fetched successfully",
                    data = users
                });
            }
            catch (Exception ex)
            {

                return BadRequest(ex.Message);
            }
        }



        [HttpPost("register")]
        public async Task<IActionResult> Register(RegisterUserDto dto)
        {
            var userId = await _authService.RegisterAsync(dto);

            if (userId <= 0)
                return BadRequest("Registration failed");


            var user = await _userRepository.GetByIdAsync(userId);

            if (user == null)
            {
                return BadRequest("Registration failed");
            }


            var response = new UserResponseDto
            {
                Id= userId,
                Username=user.Username,
                Email= user.Email,
                createdAt= user.createdAt
            };

            return Ok(new
            {
                message = "User Registered successfully",
                data = response
            });
            
        }



        [HttpPost("login")]
        public async Task<IActionResult> Login(UserLoginDto dto)
        {
            var token = await _authService.LoginAsync(dto);

            Console.WriteLine($"Token = {token}");

            if (token == null)
            {
                return Unauthorized("Invalid username or password.");
            }

            return Ok(new { Token = token });
        }


        
    }
}
