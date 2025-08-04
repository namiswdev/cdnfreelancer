using Microsoft.AspNetCore.Mvc;
using FreelancerAPI.Models;
using System.Collections.Generic;
using System.Linq;

namespace FreelancerAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class HobbyController : ControllerBase
    {
        private static List<Hobby> _hobbies = new List<Hobby>();

        // GET: api/Hobby
        [HttpGet]
        public ActionResult<IEnumerable<Hobby>> GetHobbies()
        {
            return Ok(_hobbies);
        }

        // GET: api/Hobby/5
        [HttpGet("{id}")]
        public ActionResult<Hobby> GetHobby(int id)
        {
            var hobby = _hobbies.FirstOrDefault(h => h.Id == id);
            if (hobby == null)
            {
                return NotFound();
            }
            return Ok(hobby);
        }

        // POST: api/Hobby
        [HttpPost]
        public ActionResult<Hobby> CreateHobby(Hobby hobby)
        {
            hobby.Id = _hobbies.Count + 1;
            _hobbies.Add(hobby);
            return CreatedAtAction(nameof(GetHobby), new { id = hobby.Id }, hobby);
        }

        // PUT: api/Hobby/5
        [HttpPut("{id}")]
        public IActionResult UpdateHobby(int id, Hobby hobby)
        {
            if (id != hobby.Id)
            {
                return BadRequest();
            }

            var existingHobby = _hobbies.FirstOrDefault(h => h.Id == id);
            if (existingHobby == null)
            {
                return NotFound();
            }

            var index = _hobbies.IndexOf(existingHobby);
            _hobbies[index] = hobby;

            return NoContent();
        }

        // DELETE: api/Hobby/5
        [HttpDelete("{id}")]
        public IActionResult DeleteHobby(int id)
        {
            var hobby = _hobbies.FirstOrDefault(h => h.Id == id);
            if (hobby == null)
            {
                return NotFound();
            }

            _hobbies.Remove(hobby);
            return NoContent();
        }
    }
}