using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Rewrite;
using Microsoft.EntityFrameworkCore;
using Stock_Market.DTOs.UserDTOs;
using Stock_Market.InterFaces;
using Stock_Market.Models.User;

namespace Stock_Market.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AccountController : ControllerBase
    {
        private readonly UserManager<AppUser> userManager;
        private readonly ITokenService _tokenService;
        private readonly SignInManager<AppUser> signInManager;
        public AccountController(UserManager<AppUser> userManager, ITokenService tokenService, SignInManager<AppUser> signInManager)
        {
            this.userManager = userManager;
            _tokenService = tokenService;
            this.signInManager = signInManager;
        }
        [HttpPost]
        [Route("Register")]
        public async Task<IActionResult> Register([FromBody] RegisterDTO registerDTO)
        {
            try
            {
                if(!ModelState .IsValid)
                    return BadRequest(ModelState);
                var user = new AppUser 
                {
                    UserName = registerDTO.UserName ,
                    Email = registerDTO.Email ,
                };
                var CreateUser =  await userManager.CreateAsync(user , registerDTO.Password);
                if (CreateUser.Succeeded)
                {
                    var Roleresult = await userManager.AddToRoleAsync(user, "User");
                    if (Roleresult.Succeeded)
                    {
                        return Ok(new NewUserDTO
                        {
                            Email = user.Email,
                            Username = user.UserName,
                            Token = _tokenService.CreateToken(user)
                        });
                    }
                    else
                    {
                        return StatusCode(500, Roleresult.Errors.ToList()[0].Description);

                    }

                }
                else
                    return StatusCode(500, CreateUser.Errors.ToList()[0].Description);
            }
            catch (Exception eX)
            {
                return StatusCode(500 , eX.Message);
   
            }
        }

        [HttpPost("Login")]
        public async Task<IActionResult> Login( LoginDTO loginDTO)
        { 
            if(!ModelState.IsValid)
                return BadRequest(ModelState); 

            var User = await userManager.Users.FirstOrDefaultAsync(l=>l.Email == loginDTO.Email.ToLower());

            if(User == null)
                return Unauthorized("Invalid Email");

            var result = await signInManager.CheckPasswordSignInAsync(User, loginDTO.Password , lockoutOnFailure: false);
            if (!result.Succeeded)
                return Unauthorized("Invalid  Email and Password");
            return Ok( new NewUserDTO 
            { 
                Email = User.Email,
                Username = User.UserName,
                Token= _tokenService.CreateToken(User)

            });






        }
    }
}
