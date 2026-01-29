using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using jwt.DTOs;
using jwt.Services;
using jwt.Services.Interface;
using Microsoft.AspNetCore.Authorization;

namespace jwt.Controllers.v1
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly ILogger<AuthController> _logger;

        private readonly UserManager<IdentityUser> _userManager;
        private readonly ITokenService _tokenService;


        public AuthController(ILogger<AuthController> logger, UserManager<IdentityUser> userManager, ITokenService tokenService)
        {
            _logger = logger;

            // identity.entityframework class provides us usermanager service class to manage user
            _userManager = userManager;

            _tokenService = tokenService;

        }

        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] RegisterDto registerDto)
        {
            var identityUser = new IdentityUser
            {
                Email = registerDto.Email,
                UserName = registerDto.Email,

            };
            var identityResult = await _userManager.CreateAsync(identityUser, registerDto.Password);
            if (identityResult.Succeeded)
            {
                //add roles to this user
                if (registerDto.Roles != null && registerDto.Roles.Length >= 1)
                {

                    identityResult = await _userManager.AddToRolesAsync(identityUser, registerDto.Roles);
                    if (identityResult.Succeeded)
                    {
                        return Ok(new { Message = "User registered successfully! try loggging in" });

                    }

                    return BadRequest(new
                    {
                        Message = "User registration is successfull but cannot assign specifiedrole to it!",
                        Errors = identityResult.Errors.Select(e => e.Description)
                    });
                }
            }

            return BadRequest(new
            {
                Message = "User registration failed!",
                Errors = identityResult.Errors.Select(e => e.Description)
            });

        }


        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginDto loginDto)
        {
            var identityUser = await _userManager.FindByNameAsync(loginDto.Username);
            if (identityUser != null)
            {
                var isPasswordValid = await _userManager.CheckPasswordAsync(identityUser, loginDto.Password);
                if (isPasswordValid)
                {
                    //Create token along with claims with roles
                    var roles = await _userManager.GetRolesAsync(identityUser);
                    if (roles != null && roles.Count > 0)
                    {

                        var token = _tokenService.CreateJWTTokenAsync(identityUser, roles);
                        return Ok(new { Message = "Login successful", Token = token });
                    }

                    return Unauthorized(new { Message = "User has no roles assigned contact admin" });

                }
                return Unauthorized(new { Message = "Invalid password" });
            }

            return Unauthorized(new { Message = "Invalid username" });
        }

        [Authorize(Roles = "Reader,Writer")]
        [HttpGet("Authorize")]
        public IActionResult GetAuthorize() { 
            return Ok("You are reader or writer!");
        }
    }
}
