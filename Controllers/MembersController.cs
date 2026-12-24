using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Udemy_Learns.Data;
using Udemy_Learns.Entities;

namespace Udemy_Learns.Controllers
{
    public class MembersController (AppDbContext context): BaseApiController
    {
        [HttpGet]
        public async Task<ActionResult<IReadOnlyList<AppUsers>>> GetMembers()
        {
            var member =await context.Users.ToListAsync();
            return member;
        }

        [Authorize]
        [HttpGet("{id}")]
        public async Task< ActionResult<AppUsers>> GetMemberById(string id)
        {
            var member =await context.Users.FindAsync(id);

            if (member == null) return NotFound();

            return member;
        }


    }
}
