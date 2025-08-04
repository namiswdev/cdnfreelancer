using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using FreelancerAPI.Models;
using FreelancerAPI.Data;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace FreelancerAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class UserController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public UserController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: api/User
        [HttpGet]
        public async Task<ActionResult<IEnumerable<User>>> GetUsers()
        {
            return await _context.Users
                .Include(u => u.Skillsets)
                .ThenInclude(us => us.Skillset)
                .Include(u => u.Hobbies)
                .ThenInclude(uh => uh.Hobby)
                .ToListAsync();
        }

        // GET: api/User/5
        [HttpGet("{id}")]
        public async Task<ActionResult<User>> GetUser(int id)
        {
            var user = await _context.Users
                .Include(u => u.Skillsets)
                .ThenInclude(us => us.Skillset)
                .Include(u => u.Hobbies)
                .ThenInclude(uh => uh.Hobby)
                .FirstOrDefaultAsync(u => u.Id == id);

            if (user == null)
            {
                return NotFound();
            }

            return user;
        }

        // POST: api/User
        [HttpPost]
        public async Task<ActionResult<User>> CreateUser(User user)
        {
            _context.Users.Add(user);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetUser), new { id = user.Id }, user);
        }

        // POST: api/User/5/skillsets
        [HttpPost("{userId}/skillsets")]
        public async Task<IActionResult> AddUserSkillset(int userId, [FromBody] int skillsetId)
        {
            var user = await _context.Users.FindAsync(userId);
            var skillset = await _context.Skillsets.FindAsync(skillsetId);

            if (user == null || skillset == null)
            {
                return NotFound();
            }

            var userSkillset = new UserSkillset
            {
                UserId = userId,
                SkillsetId = skillsetId,
                User = user,
                Skillset = skillset
            };

            _context.UserSkillsets.Add(userSkillset);
            await _context.SaveChangesAsync();

            return Ok();
        }

        // POST: api/User/5/hobbies
        [HttpPost("{userId}/hobbies")]
        public async Task<IActionResult> AddUserHobby(int userId, [FromBody] int hobbyId)
        {
            var user = await _context.Users.FindAsync(userId);
            var hobby = await _context.Hobbies.FindAsync(hobbyId);

            if (user == null || hobby == null)
            {
                return NotFound();
            }

            var userHobby = new UserHobby
            {
                UserId = userId,
                HobbyId = hobbyId,
                User = user,
                Hobby = hobby
            };

            _context.UserHobbies.Add(userHobby);
            await _context.SaveChangesAsync();

            return Ok();
        }

        // PUT: api/User/5
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateUser(int id, User user)
        {
            if (id != user.Id)
            {
                return BadRequest();
            }

            _context.Entry(user).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!UserExists(id))
                {
                    return NotFound();
                }
                else
                {
                    throw;
                }
            }

            return NoContent();
        }

        // DELETE: api/User/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteUser(int id)
        {
            var user = await _context.Users.FindAsync(id);
            if (user == null)
            {
                return NotFound();
            }

            _context.Users.Remove(user);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        // DELETE: api/User/5/skillsets/1
        [HttpDelete("{userId}/skillsets/{skillsetId}")]
        public async Task<IActionResult> RemoveUserSkillset(int userId, int skillsetId)
        {
            var userSkillset = await _context.UserSkillsets
                .FirstOrDefaultAsync(us => us.UserId == userId && us.SkillsetId == skillsetId);

            if (userSkillset == null)
            {
                return NotFound();
            }

            _context.UserSkillsets.Remove(userSkillset);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        // DELETE: api/User/5/hobbies/1
        [HttpDelete("{userId}/hobbies/{hobbyId}")]
        public async Task<IActionResult> RemoveUserHobby(int userId, int hobbyId)
        {
            var userHobby = await _context.UserHobbies
                .FirstOrDefaultAsync(uh => uh.UserId == userId && uh.HobbyId == hobbyId);

            if (userHobby == null)
            {
                return NotFound();
            }

            _context.UserHobbies.Remove(userHobby);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        private bool UserExists(int id)
        {
            return _context.Users.Any(e => e.Id == id);
        }
    }
}