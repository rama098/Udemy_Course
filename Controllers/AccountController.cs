using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Globalization;
using System.Security.Cryptography;
using System.Text;
using Udemy_Learns.Data;
using Udemy_Learns.DTOs;
using Udemy_Learns.Entities;
using Udemy_Learns.Extensions;
using Udemy_Learns.Interfaces;

namespace Udemy_Learns.Controllers
{

    public class AccountController(AppDbContext _context,ITokenService _TokenServ) : BaseApiController
    {
        [HttpPost("Register")]
        public async Task<ActionResult<UserDTO>> Register(RegisterDTO regDto)
        {
            if (await EmailExistorNot(regDto.Email)) return BadRequest("Email Already Exits");

            using var hmac = new HMACSHA512();

            var user = new AppUsers
            {
                DisplayName = regDto.DisplayName,
                Email = regDto.Email,
                PasswordHash = hmac.ComputeHash(Encoding.UTF8.GetBytes(regDto.Password)),
                PasswordSalt = hmac.Key
            };

            _context.Users.Add(user);
            await _context.SaveChangesAsync();

            return user.toDTO(_TokenServ);
        }

        [HttpPost("Login")]
        public async Task<ActionResult<UserDTO>> Login(LoginDTO loginDTO)
        {
            var user = await _context.Users.FirstOrDefaultAsync(x => x.Email.ToLower() == loginDTO.email.ToLower());

            if (user == null) return Unauthorized("Invalid Email Address");

            using var hamc = new HMACSHA512(user.PasswordSalt);

            var computedHash = hamc.ComputeHash(Encoding.UTF8.GetBytes(loginDTO.password));

            for (var i = 0; i < computedHash.Length; i++)
            {
                if (computedHash[i] != user.PasswordHash[i]) return Unauthorized("Invalid Password");
            }

            return user.toDTO(_TokenServ);
        }

        private async Task<bool> EmailExistorNot(string email)
        {
            return await _context.Users.AnyAsync(x => x.Email.ToLower() == email.ToLower());
        }
    }
}
