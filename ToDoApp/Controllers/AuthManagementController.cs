using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using ToDoApp.Configuration;
using ToDoApp.Models.DTOs.Requests;
using ToDoApp.Models.DTOs.Responses;
using System.IdentityModel.Tokens.Jwt;
using System.Text;
using Microsoft.IdentityModel.Tokens;
using System.Security.Claims;

namespace ToDoApp.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthManagementController : ControllerBase
    {
        private readonly UserManager<IdentityUser> _userManager;

        private readonly JwtConfig _jwtConfig;

        public AuthManagementController(UserManager<IdentityUser> userManager, IOptionsMonitor<JwtConfig> optionsMonitor)
        {
             _userManager = userManager;
            _jwtConfig = optionsMonitor.CurrentValue;
        }

        [Route("Register")]
        [HttpPost]
        public async Task<IActionResult> Register([FromBody]UserRegistrationDto user)
        {
            //to validate model state
            if (ModelState.IsValid)
            {
                //to check existing user
                var existingUser = await _userManager.FindByEmailAsync(user.Email);

                if (existingUser != null)
                {
                    return BadRequest(new RegistrationResponse()
                    {
                        Errors = new List<string>() { "Email already in use" },
                        Success = false
                    });

                }

                var newUser = new IdentityUser() { Email = user.Email, UserName = user.UserName };

                var isCreated = await _userManager.CreateAsync(newUser, user.Password);

                if (isCreated.Succeeded)
                {
                   var jwtToken= GenerateJwtToken(newUser);

                    return Ok(new RegistrationResponse()
                    {
                        
                        Success = true,
                        Token = jwtToken
                    });

                }
                else
                {
                    return BadRequest(new RegistrationResponse()
                    {
                        Errors = isCreated.Errors.Select(x => x.Description).ToList(),
                        Success = false
                    });
                }
            }

            return BadRequest(new RegistrationResponse()
            {
                Errors = new List<string>() { "Invalid payload" },
                Success = false
            });
        }

        [Route("Login")]
        [HttpPost]
        public async Task<IActionResult> Login([FromBody]UserLoginRequestDto user)
        {
            if (ModelState.IsValid)
            {
                var existingUser = await _userManager.FindByEmailAsync(user.Email);

                if (existingUser == null)
                {
                    return BadRequest(new RegistrationResponse()
                    {
                        Errors = new List<string>() { "Invalid login request" },
                        Success = false
                    });
                }

                var isValid = await _userManager.CheckPasswordAsync(existingUser, user.Password);
                if (isValid)
                {
                    var jwtToken = GenerateJwtToken(existingUser);
                    return Ok(new RegistrationResponse()
                    {
                        Token = jwtToken,
                        Success = true
                    });
                }
                else
                {
                    return BadRequest(new RegistrationResponse()
                    {
                        Errors = new List<string>() { "Invalid login request" },
                        Success = false
                    });
                }
            }

            return BadRequest(new RegistrationResponse()
            {
                Errors=new List<string>() { "Invalid payload"},
                Success=false
            });
        }

        //To generate the jwt token
        private string GenerateJwtToken(IdentityUser user)
        {
            // Implementation for generating JWT token goes here
            // This typically involves creating claims, signing the token, and returning it as a string
            var jwtTokenHandler = new JwtSecurityTokenHandler();
            
            var key=Encoding.ASCII.GetBytes(_jwtConfig.Secret);

            var tokenDescriptor=new SecurityTokenDescriptor
            {
                Subject = new ClaimsIdentity(new[]
                {
                    new Claim("id", user.Id),
                    new Claim(JwtRegisteredClaimNames.Email, user.Email),
                    new Claim(JwtRegisteredClaimNames.Sub, user.Email),
                    new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
                }),
                Expires = DateTime.UtcNow.AddHours(6),
                SigningCredentials = new SigningCredentials(new SymmetricSecurityKey(key), SecurityAlgorithms.HmacSha256Signature)
            };
            var token =jwtTokenHandler.CreateToken(tokenDescriptor);
            var jwtToken= jwtTokenHandler.WriteToken(token);

            return jwtToken;

        }
    }
}
