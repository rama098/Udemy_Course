using Udemy_Learns.Entities;

namespace Udemy_Learns.Interfaces
{
    public interface ITokenService
    {
        string CreateToken(AppUsers user);
    }
}
