using Microsoft.AspNetCore.Mvc;
using FreelancerAPI.Models;
using System.Collections.Generic;
using System.Linq;

namespace FreelancerAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class SkillsetController : ControllerBase
    {
        private static List<Skillset> _skillsets = new List<Skillset>();

        // GET: api/Skillset
        [HttpGet]
        public ActionResult<IEnumerable<Skillset>> GetSkillsets()
        {
            return Ok(_skillsets);
        }

        // GET: api/Skillset/5
        [HttpGet("{id}")]
        public ActionResult<Skillset> GetSkillset(int id)
        {
            var skillset = _skillsets.FirstOrDefault(s => s.Id == id);
            if (skillset == null)
            {
                return NotFound();
            }
            return Ok(skillset);
        }

        // POST: api/Skillset
        [HttpPost]
        public ActionResult<Skillset> CreateSkillset(Skillset skillset)
        {
            skillset.Id = _skillsets.Count + 1;
            _skillsets.Add(skillset);
            return CreatedAtAction(nameof(GetSkillset), new { id = skillset.Id }, skillset);
        }

        // PUT: api/Skillset/5
        [HttpPut("{id}")]
        public IActionResult UpdateSkillset(int id, Skillset skillset)
        {
            if (id != skillset.Id)
            {
                return BadRequest();
            }

            var existingSkillset = _skillsets.FirstOrDefault(s => s.Id == id);
            if (existingSkillset == null)
            {
                return NotFound();
            }

            var index = _skillsets.IndexOf(existingSkillset);
            _skillsets[index] = skillset;

            return NoContent();
        }

        // DELETE: api/Skillset/5
        [HttpDelete("{id}")]
        public IActionResult DeleteSkillset(int id)
        {
            var skillset = _skillsets.FirstOrDefault(s => s.Id == id);
            if (skillset == null)
            {
                return NotFound();
            }

            _skillsets.Remove(skillset);
            return NoContent();
        }
    }
}