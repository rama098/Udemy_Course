using Udemy_Learns.DTOs;
using Udemy_Learns.Entities;
using Udemy_Learns.Interfaces;

namespace Udemy_Learns.Extensions
{
    public static class AppUserExtension
    {
        public static UserDTO toDTO(this AppUsers user, ITokenService _TokenServ)
        {
            return new UserDTO
            {
                Id = user.Id,
                Email = user.Email,
                DisplayName = user.DisplayName,
                Token = _TokenServ.CreateToken(user)
            };
        }
    }
}
