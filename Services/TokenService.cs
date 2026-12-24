using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using Udemy_Learns.Entities;
using Udemy_Learns.Interfaces;

namespace Udemy_Learns.Services
{
    public class TokenService(IConfiguration config) : ITokenService
    {
        public string CreateToken(AppUsers user)
        {
            var tokenKey = config["TokenKey"] ?? throw new Exception("Cannot get token key");

            if (tokenKey.Length < 64)
            {
                throw new Exception("My Token need to be >=64 character");
            }

            //SymmetricSecurityKey means that the same key one of the most used for encrypt & decrypt the information
            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(tokenKey));


            //what we should store inside CLAIMS information about user
            var claims = new List<Claim> {

            new Claim(ClaimTypes.Email,user.Email),
            new Claim(ClaimTypes.NameIdentifier,user.Id)
                     };

            //it will creates securityKey Alorithm
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha512Signature);

            var tokenDescriptor = new SecurityTokenDescriptor
            {
                Subject = new ClaimsIdentity(claims),
                Expires = DateTime.UtcNow.AddDays(7),
                SigningCredentials = creds
            };


            var tokenHandler = new JwtSecurityTokenHandler();

            var token = tokenHandler.CreateToken(tokenDescriptor);

            return tokenHandler.WriteToken(token);

        }
    }
}
