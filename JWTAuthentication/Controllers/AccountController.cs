using JWTAuthentication.Data;
using JWTAuthentication.Interfaces;
using JWTAuthentication.Models.API;
using JWTAuthentication.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace JWTAuthentication.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AccountController : ControllerBase
    {
        private readonly JwtService _jwtService;
        private readonly AppDbContext _appdbcontext;
        private readonly IPasswordService _passwordService;
        public AccountController(JwtService jwtService, AppDbContext appDbContext, IPasswordService passwordService)
        {
            _jwtService = jwtService;
            _appdbcontext = appDbContext;
            _passwordService = passwordService;
        }

        [HttpPost("login")]
        [AllowAnonymous]
        public async Task<ActionResult<LoginResponseModel>> Login(LoginRequestModel request)
        {
            var result = await _jwtService.Authenticate(request);

            if (result == null)
            {
                return Unauthorized();
            }

            return Ok(result);
        }

        [HttpGet("get-account-list")]
       [Authorize]
        public async Task<IEnumerable<UserAccount>> GetAccounts()
        {
            return await _appdbcontext.UserAccounts.ToListAsync();
        }

        [HttpGet("get-account-id/{id}")]
        //[Authorize]
        public async Task<UserAccount?> GetAccountById(int id)
        {
            return await _appdbcontext.UserAccounts.FirstOrDefaultAsync(x=>x.Id == id);
        }

        [HttpPost("create-account")]
       // [Authorize]
        public async Task<ActionResult> CreateAccount([FromBody] UserAccount request)
        {
            if(string.IsNullOrEmpty(request.UserName) || string.IsNullOrEmpty(request.Email) || string.IsNullOrEmpty(request.Password))
            {
                return BadRequest("Invalid Request");
            }

            request.Password = _passwordService.HashPassword(request.Password);
            await _appdbcontext.UserAccounts.AddAsync(request);
            await _appdbcontext.SaveChangesAsync();

            return CreatedAtAction(nameof(GetAccountById),new { id = request.Id }, request);
        }

    }
}
