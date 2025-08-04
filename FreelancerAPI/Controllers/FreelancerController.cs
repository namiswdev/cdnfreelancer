using Microsoft.AspNetCore.Mvc;
using FreelancerAPI.Models;
using FreelancerAPI.Application.Services;

namespace FreelancerAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class FreelancerController : ControllerBase
    {
        private readonly FreelancerService _service;

        public FreelancerController(FreelancerService service)
        {
            _service = service;
        }

        // GET: api/Freelancer
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Freelancer>>> GetFreelancers()
        {
            var freelancers = await _service.GetAllFreelancersAsync();
            return Ok(freelancers);
        }

        // GET: api/Freelancer/5
        [HttpGet("{id}")]
        public async Task<ActionResult<Freelancer>> GetFreelancer(int id)
        {
            var freelancer = await _service.GetFreelancerByIdAsync(id);
            if (freelancer == null)
            {
                return NotFound();
            }
            return Ok(freelancer);
        }

        // GET: api/Freelancer/search
        [HttpGet("search")]
        public async Task<ActionResult<IEnumerable<Freelancer>>> SearchFreelancers([FromQuery] string? name = null, [FromQuery] string? email = null)
        {
            var results = await _service.SearchFreelancersAsync(name, email);
            return Ok(results);
        }

        // POST: api/Freelancer
        [HttpPost]
        public async Task<ActionResult<Freelancer>> CreateFreelancer(Freelancer freelancer)
        {
            var createdFreelancer = await _service.CreateFreelancerAsync(freelancer);
            return CreatedAtAction(nameof(GetFreelancer), new { id = createdFreelancer.Id }, createdFreelancer);
        }

        // PUT: api/Freelancer/5
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateFreelancer(int id, Freelancer freelancer)
        {
            try
            {
                await _service.UpdateFreelancerAsync(id, freelancer);
                return NoContent();
            }
            catch (KeyNotFoundException)
            {
                return NotFound();
            }
            catch (ArgumentException)
            {
                return BadRequest();
            }
        }

        // DELETE: api/Freelancer/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteFreelancer(int id)
        {
            try
            {
                await _service.DeleteFreelancerAsync(id);
                return NoContent();
            }
            catch (KeyNotFoundException)
            {
                return NotFound();
            }
        }

        // PATCH: api/Freelancer/{id}/archive
        [HttpPatch("{id}/archive")]
        public async Task<IActionResult> ArchiveFreelancer(int id)
        {
            try
            {
                await _service.ArchiveFreelancerAsync(id);
                return NoContent();
            }
            catch (KeyNotFoundException)
            {
                return NotFound();
            }
        }

        // PATCH: api/Freelancer/{id}/unarchive
        [HttpPatch("{id}/unarchive")]
        public async Task<IActionResult> UnarchiveFreelancer(int id)
        {
            try
            {
                await _service.UnarchiveFreelancerAsync(id);
                return NoContent();
            }
            catch (KeyNotFoundException)
            {
                return NotFound();
            }
        }
    }
}