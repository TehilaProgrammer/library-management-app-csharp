using Library.Core.Models;
using Library.Core.Service;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace LibraryAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {

        private readonly IConfiguration _configuration;
        private readonly IClientService _clientService;

        public AuthController(IConfiguration configuration,IClientService clientService)
        {
            _configuration = configuration;
            _clientService = clientService;
        }

        [HttpPost("signIn")]
        public IActionResult signIn([FromBody] LoginModel loginModel)
        {
            var client = _clientService.GetClientByEmail(loginModel.Email);
            if (client==null)
            {
                return NotFound("Client not found.");
            }
            if(!BCrypt.Net.BCrypt.Verify(loginModel.Password, client.Password))
            {
                return Unauthorized("Incorrect password.");
            }

            else
            {
                var claims=new List<Claim>();
                    claims = new List<Claim>()
                    {
                    new Claim(ClaimTypes.Name, client.FullName),
                    new Claim(ClaimTypes.Role, client.UserType==Type_User_Enum.Librarian?"Laibrarian":"Client"),
                    };

                var secretKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_configuration.GetValue<string>("JWT:Key")));
                var signinCredentials = new SigningCredentials(secretKey, SecurityAlgorithms.HmacSha256);

                var tokenOptions = new JwtSecurityToken(
                    issuer: _configuration.GetValue<string>("JWT:Issuer"),
                    audience: _configuration.GetValue<string>("JWT:Audience"),
                    claims: claims,
                    expires: DateTime.Now.AddMinutes(60),
                    signingCredentials: signinCredentials
                );

                var tokenString = new JwtSecurityTokenHandler().WriteToken(tokenOptions);
                return Ok(new { Token = tokenString ,Id=client.Id, currClient=client});
            }
            return Unauthorized();
        }

        [HttpPost("signUp")]
        public ActionResult<Client> SignUp([FromBody] SignUpModel signUpModel)
        {
            if (_clientService.GetClientByEmail(signUpModel.Email) != null)
            {
                return BadRequest("Email already in use.");
            }

            var hashedPassword = BCrypt.Net.BCrypt.HashPassword(signUpModel.Password);
            Client newClient = new Client
            {
                FullName = signUpModel.FullName,
                Email = signUpModel.Email,
                Password = hashedPassword,
                UserType = signUpModel.UserType,
                NumOfBook = 0,
                NumOfChildren = 0,
                MaxBook=3
            };
            switch (newClient.UserType)
            {
                case Type_User_Enum.Regular_subscription:
                    break;
                case Type_User_Enum.Student_subscription:
                    newClient.MaxBook = 5;
                    break;
                case Type_User_Enum.Parent_subscription:
                    newClient.NumOfChildren = signUpModel.NumOfChildren ?? 0;
                    newClient.MaxBook = 2 * (newClient.NumOfChildren ?? 0) ;
                    break;
            }
            var createdClient = _clientService.addClient(newClient);
            var claims = new List<Claim>()
                    {
                    new Claim(ClaimTypes.Name, createdClient.FullName),
                    new Claim(ClaimTypes.Role, "client")
                    };
            var secretKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_configuration["JWT:Key"]));
            var signinCredentials = new SigningCredentials(secretKey, SecurityAlgorithms.HmacSha256);

            var tokenOptions = new JwtSecurityToken(
                issuer: _configuration["JWT:Issuer"],
                audience: _configuration["JWT:Audience"],
                claims: claims,
                expires: DateTime.Now.AddMinutes(60),
                signingCredentials: signinCredentials
            );

            var tokenString = new JwtSecurityTokenHandler().WriteToken(tokenOptions);

            return CreatedAtAction(nameof(SignIn), new { id = createdClient.Id }, new { Client = createdClient, Token = tokenString });
        }
    }



}

