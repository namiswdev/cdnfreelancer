using FreelancerAPI.Data;
using FreelancerAPI.Domain.Interfaces;
using FreelancerAPI.Models;
using Microsoft.EntityFrameworkCore;

namespace FreelancerAPI.Infrastructure.Repositories
{
    public class FreelancerRepository : IFreelancerRepository
    {
        private readonly ApplicationDbContext _context;

        public FreelancerRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Freelancer>> GetAllAsync()
        {
            return await _context.Freelancers.ToListAsync();
        }

        public async Task<Freelancer?> GetByIdAsync(int id)
        {
            return await _context.Freelancers.FindAsync(id);
        }

        public async Task<IEnumerable<Freelancer>> SearchAsync(string? name, string? email)
        {
            var query = _context.Freelancers.AsQueryable();

            if (!string.IsNullOrWhiteSpace(name))
            {
                query = query.Where(f => EF.Functions.Like(f.Name, $"%{name}%"));
            }

            if (!string.IsNullOrWhiteSpace(email))
            {
                query = query.Where(f => EF.Functions.Like(f.Email, $"%{email}%"));
            }

            return await query.ToListAsync();
        }

        public async Task<Freelancer> AddAsync(Freelancer freelancer)
        {
            _context.Freelancers.Add(freelancer);
            await _context.SaveChangesAsync();
            return freelancer;
        }

        public async Task UpdateAsync(Freelancer freelancer)
        {
            _context.Entry(freelancer).State = EntityState.Modified;
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var freelancer = await GetByIdAsync(id);
            if (freelancer != null)
            {
                _context.Freelancers.Remove(freelancer);
                await _context.SaveChangesAsync();
            }
        }

        public async Task<bool> ExistsAsync(int id)
        {
            return await _context.Freelancers.AnyAsync(f => f.Id == id);
        }
    }
}