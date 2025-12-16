using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MediatR;
using Medhasya.Smriti.Application.Users.Commands;
using Medhasya.Smriti.Application.Users.Queries;
using System.Security.Claims;
using System.IdentityModel.Tokens.Jwt;
using Microsoft.IdentityModel.Tokens;

namespace Medhasya.Smriti.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Produces("application/json")]
    public class AuthController : ControllerBase
    {
        private readonly IMediator _mediator;
        private readonly IConfiguration _configuration;

        public AuthController(IMediator mediator, IConfiguration configuration)
        {
            _mediator = mediator;
            _configuration = configuration;
        }

        [HttpPost("login")]
        [AllowAnonymous]
        public async Task<IActionResult> Login([FromBody] LoginRequest request)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            try
            {
                // Get user from database by email
                var query = new GetUserByEmailQuery { Email = request.Email };
                var user = await _mediator.Send(query);

                if (user == null)
                {
                    // Create new user
                    var createCommand = new CreateUserCommand
                    {
                        Email = request.Email,
                        FirstName = request.FirstName ?? "User",
                        LastName = request.LastName ?? ""
                    };
                    var newUser = await _mediator.Send(createCommand);
                    var token = GenerateToken(newUser.Id.ToString());
                    return Ok(new { token, userId = newUser.Id, email = newUser.Email });
                }

                var jwtToken = GenerateToken(user.Id.ToString());
                return Ok(new { token = jwtToken, userId = user.Id, email = user.Email });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "An error occurred during login", error = ex.Message });
            }
        }

        [HttpPost("register")]
        [AllowAnonymous]
        public async Task<IActionResult> Register([FromBody] RegisterRequest request)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            try
            {
                var command = new CreateUserCommand
                {
                    Email = request.Email,
                    FirstName = request.FirstName,
                    LastName = request.LastName
                };

                var user = await _mediator.Send(command);
                var token = GenerateToken(user.Id.ToString());
                return Ok(new { token, userId = user.Id, email = user.Email });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "An error occurred during registration", error = ex.Message });
            }
        }

        [HttpPost("refresh-token")]
        [Authorize]
        public IActionResult RefreshToken()
        {
            try
            {
                var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
                if (string.IsNullOrEmpty(userId))
                    return Unauthorized();

                var newToken = GenerateToken(userId);
                return Ok(new { token = newToken });
            }
            catch
            {
                return Unauthorized();
            }
        }

        [HttpPost("logout")]
        [Authorize]
        public IActionResult Logout()
        {
            return Ok(new { message = "Logged out successfully" });
        }

        [HttpPost("external-login")]
        [AllowAnonymous]
        public async Task<IActionResult> ExternalLogin([FromBody] ExternalLoginRequest request)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            try
            {
                if (string.IsNullOrEmpty(request.Email))
                    return BadRequest(new { message = "Email is required" });

                // Try to get existing user by email
                var query = new GetUserByEmailQuery { Email = request.Email };
                var userDto = await _mediator.Send(query);

                if (userDto == null)
                {
                    // Create new user from external provider
                    var createCommand = new CreateUserCommand
                    {
                        Email = request.Email,
                        FirstName = request.FirstName ?? "User",
                        LastName = request.LastName ?? ""
                    };
                    var createdUser = await _mediator.Send(createCommand);
                    
                    // Store the external provider information and update the user
                    if (!string.IsNullOrEmpty(request.ExternalProvider) && !string.IsNullOrEmpty(request.ExternalId))
                    {
                        switch (request.ExternalProvider.ToLower())
                        {
                            case "facebook":
                                createdUser.FacebookId = request.ExternalId;
                                break;
                            case "google":
                                createdUser.GoogleId = request.ExternalId;
                                break;
                            case "azureb2c":
                            case "microsoft":
                                createdUser.MicrosoftId = request.ExternalId;
                                break;
                        }
                        createdUser.AuthenticationProvider = request.ExternalProvider;
                        
                        // Update the user in the database
                        var updateCommand = new UpdateUserCommand
                        {
                            Id = createdUser.Id,
                            FirstName = createdUser.FirstName,
                            LastName = createdUser.LastName,
                            Email = createdUser.Email,
                            Headline = createdUser.Headline ?? "",
                            About = createdUser.About ?? "",
                            Location = createdUser.Location ?? "",
                            ProfileImageUrl = createdUser.ProfileImageUrl ?? ""
                        };
                        await _mediator.Send(updateCommand);
                    }
                    
                    var token = GenerateToken(createdUser.Id.ToString());
                    return Ok(new { token, userId = createdUser.Id, email = createdUser.Email, externalProvider = request.ExternalProvider });
                }
                else
                {
                    // Get the full user entity from database
                    var getUserQuery = new GetUserByIdQuery(userDto.Id);
                    var user = await _mediator.Send(getUserQuery);
                    
                    if (user != null)
                    {
                        // Update existing user with external provider if not already set
                        if (!string.IsNullOrEmpty(request.ExternalProvider) && !string.IsNullOrEmpty(request.ExternalId))
                        {
                            bool needsUpdate = false;
                            switch (request.ExternalProvider.ToLower())
                            {
                                case "facebook":
                                    if (string.IsNullOrEmpty(user.FacebookId))
                                    {
                                        user.FacebookId = request.ExternalId;
                                        needsUpdate = true;
                                    }
                                    break;
                                case "google":
                                    if (string.IsNullOrEmpty(user.GoogleId))
                                    {
                                        user.GoogleId = request.ExternalId;
                                        needsUpdate = true;
                                    }
                                    break;
                                case "azureb2c":
                                case "microsoft":
                                    if (string.IsNullOrEmpty(user.MicrosoftId))
                                    {
                                        user.MicrosoftId = request.ExternalId;
                                        needsUpdate = true;
                                    }
                                    break;
                            }
                            
                            if (needsUpdate && string.IsNullOrEmpty(user.AuthenticationProvider))
                            {
                                user.AuthenticationProvider = request.ExternalProvider;
                                var updateCommand = new UpdateUserCommand
                                {
                                    Id = user.Id,
                                    FirstName = user.FirstName,
                                    LastName = user.LastName,
                                    Email = user.Email,
                                    Headline = user.Headline ?? "",
                                    About = user.About ?? "",
                                    Location = user.Location ?? "",
                                    ProfileImageUrl = user.ProfileImageUrl ?? ""
                                };
                                await _mediator.Send(updateCommand);
                            }
                        }
                    }

                    var jwtToken = GenerateToken(userDto?.Id.ToString() ?? "");
                    return Ok(new { token = jwtToken, userId = userDto?.Id, email = userDto?.Email, externalProvider = request.ExternalProvider });
                }
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "An error occurred during external login", error = ex.Message });
            }
        }

        [HttpGet("me")]
        [Authorize]
        public async Task<IActionResult> GetCurrentUser()
        {
            try
            {
                var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
                if (string.IsNullOrEmpty(userIdClaim))
                    return Unauthorized();

                if (!Guid.TryParse(userIdClaim, out var userId))
                    return Unauthorized();

                var query = new GetUserByIdQuery(userId);
                var user = await _mediator.Send(query);

                if (user == null)
                    return NotFound();

                return Ok(user);
            }
            catch
            {
                return Unauthorized();
            }
        }

        private string GenerateToken(string userId)
        {
            var tokenHandler = new JwtSecurityTokenHandler();
            var key = System.Text.Encoding.ASCII.GetBytes(_configuration["Jwt:SecretKey"] ?? "your-secret-key-min-32-chars-required-for-production-use-only");

            var tokenDescriptor = new SecurityTokenDescriptor
            {
                Subject = new ClaimsIdentity(new[]
                {
                    new Claim(ClaimTypes.NameIdentifier, userId),
                    new Claim(ClaimTypes.Email, "user@example.com"),
                    new Claim("oid", userId)
                }),
                Expires = DateTime.UtcNow.AddHours(24),
                SigningCredentials = new SigningCredentials(
                    new SymmetricSecurityKey(key),
                    SecurityAlgorithms.HmacSha256Signature)
            };

            var token = tokenHandler.CreateToken(tokenDescriptor);
            return tokenHandler.WriteToken(token);
        }
    }

    public class LoginRequest
    {
        public string Email { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
    }

    public class RegisterRequest
    {
        public string Email { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Password { get; set; }
    }

    public class ExternalLoginRequest
    {
        public string Email { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string ExternalProvider { get; set; }
        public string ExternalId { get; set; }
    }
}
