using AutoMapper;
using backend.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
namespace user.Controller
{   [AllowAnonymous]
    [Route("api/[controller]")]
    [ApiController]    
        public class UserController:ControllerBase
        {
            private readonly IUserRepository _repo;

            private readonly IMapper _map;
            private readonly TokenService _tokenService;
            public UserController(IUserRepository repo,TokenService tokenService,IMapper map)
            {
                _tokenService=tokenService;
                _repo=repo;
                _map=map;
            }
            [AllowAnonymous]
            [HttpPost]
            [Route("register")]
            
            public async Task<IActionResult> registerUser([FromBody] UserDTO user)
            {
                if (string.IsNullOrEmpty(user.username))
                    return BadRequest("UserName is required");

                if (user.username.Length <= 2)
                    return BadRequest("Username length must be greater than 3");

                if (string.IsNullOrEmpty(user.email))
                    return BadRequest("Email is required");

                if (string.IsNullOrEmpty(user.password))
                    return BadRequest("Password is required");

                if (user.password.Length <= 8)
                    return BadRequest("Password length must be greater than 8");

                var existingUser =await _repo.FindUserByEmail(user.email);
                if (existingUser != null)
                    return BadRequest("User Already Exists. Please Login...");
                var passHasher=new PasswordHasher<string>();

                var userDetails = new UserModel
                {
                    username = user.username,
                    email = user.email,
                    password = passHasher.HashPassword(null,user.password)
                };

                var m=_map.Map<UserDTO>(user);
                await _repo.registerUser(userDetails);
                return Ok(new UserResponseDTO{
                    username=userDetails.username,email=userDetails.email
                });
            }

        
        [HttpPost]
        [AllowAnonymous]
        [Route("login")]
       public async Task<IActionResult> login(UserDTO user)
        {
            if (string.IsNullOrEmpty(user.email))
                return BadRequest("Email is required");

            if (string.IsNullOrEmpty(user.password))
                return BadRequest("Password is required");

            var u =await  _repo.FindUserByEmail((string)user.email);

            if (u == null)
                return BadRequest("Invalid Email");

            var hasher = new PasswordHasher<string>();
            var result = hasher.VerifyHashedPassword(null,u.password,user.password);

            if (result != PasswordVerificationResult.Success)
                return BadRequest("Invalid Password");
            var token = _tokenService.generateToken(u);
            return Ok(new { token });
        }
            
        }
        
    } 

   


   
