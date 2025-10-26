using JWTAuthentication.Data;
using JWTAuthentication.Interfaces;
using JWTAuthentication.Models.API;
using Microsoft.IdentityModel.Tokens;
using System.Text;
using System.Security.Claims;
using System.IdentityModel.Tokens.Jwt;

namespace JWTAuthentication.Services
{
    public class JwtService
    {
        private readonly AppDbContext _appDbContext;
        private readonly IConfiguration _configuration;
        private readonly IPasswordService _passwordService;
        public JwtService(AppDbContext dbcontext,IConfiguration configuration, IPasswordService passwordService)
        {
            _appDbContext = dbcontext;
            _configuration = configuration;
            _passwordService = passwordService;

        }

        public async Task<LoginResponseModel?> Authenticate(LoginRequestModel request)
        {
            if (string.IsNullOrEmpty(request.Username) || string.IsNullOrEmpty(request.Password)) return null;

            var userAccount = _appDbContext.UserAccounts.FirstOrDefault(account=>account.UserName == request.Username);

            if(userAccount !=null || _passwordService.VerifyPassword(userAccount?.Password, request.Password))
            {
                var issuer = _configuration["JWTConfig:Issuer"];
                var audience = _configuration["JWTConfig:Audience"];
                var secretKey = _configuration["JWTConfig:Key"];
                var signingKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secretKey));
                //string key =  new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_configuration["JWTConfig:Key"])).ToString();
                var tokenvaliditymins = _configuration.GetValue<int>("JWTConfig:TokenValidityMins");
                var tokenexpiry = DateTime.Now.AddMinutes(tokenvaliditymins);
                var tokenDescriptor = new SecurityTokenDescriptor{
                    Subject = new ClaimsIdentity(new[] { 
                        new Claim(JwtRegisteredClaimNames.Name,request.Username) 
                    }) ,
                    Expires = tokenexpiry,
                    Issuer = issuer,
                    Audience = audience,
                    SigningCredentials = new SigningCredentials(signingKey, SecurityAlgorithms.HmacSha256Signature)

                };

                var tokenHandler = new JwtSecurityTokenHandler();
                var securityToken = tokenHandler.CreateToken(tokenDescriptor);
                var  accessToken = tokenHandler.WriteToken(securityToken);

                return new LoginResponseModel
                {
                    AccessToken = accessToken,
                    Username = request.Username,
                    ExpiresIn = (int)tokenexpiry.Subtract(DateTime.Now).TotalSeconds
                };

            }
            return null;
        }
    }
}
