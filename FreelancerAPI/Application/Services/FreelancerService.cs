using FreelancerAPI.Domain.Interfaces;
using FreelancerAPI.Models;

namespace FreelancerAPI.Application.Services
{
    public class FreelancerService
    {
        private readonly IFreelancerRepository _repository;

        public FreelancerService(IFreelancerRepository repository)
        {
            _repository = repository;
        }

        public async Task<IEnumerable<Freelancer>> GetAllFreelancersAsync()
        {
            return await _repository.GetAllAsync();
        }

        public async Task<Freelancer?> GetFreelancerByIdAsync(int id)
        {
            return await _repository.GetByIdAsync(id);
        }

        public async Task<IEnumerable<Freelancer>> SearchFreelancersAsync(string? name, string? email)
        {
            return await _repository.SearchAsync(name, email);
        }

        public async Task<Freelancer> CreateFreelancerAsync(Freelancer freelancer)
        {
            freelancer.RegisteredDate = DateTime.UtcNow;
            return await _repository.AddAsync(freelancer);
        }

        public async Task UpdateFreelancerAsync(int id, Freelancer freelancer)
        {
            if (id != freelancer.Id)
            {
                throw new ArgumentException("Id mismatch");
            }

            if (!await _repository.ExistsAsync(id))
            {
                throw new KeyNotFoundException($"Freelancer with id {id} not found");
            }

            await _repository.UpdateAsync(freelancer);
        }

        public async Task DeleteFreelancerAsync(int id)
        {
            if (!await _repository.ExistsAsync(id))
            {
                throw new KeyNotFoundException($"Freelancer with id {id} not found");
            }

            await _repository.DeleteAsync(id);
        }

        public async Task ArchiveFreelancerAsync(int id)
        {
            var freelancer = await _repository.GetByIdAsync(id);
            if (freelancer == null)
            {
                throw new KeyNotFoundException($"Freelancer with id {id} not found");
            }

            freelancer.IsArchived = true;
            await _repository.UpdateAsync(freelancer);
        }

        public async Task UnarchiveFreelancerAsync(int id)
        {
            var freelancer = await _repository.GetByIdAsync(id);
            if (freelancer == null)
            {
                throw new KeyNotFoundException($"Freelancer with id {id} not found");
            }

            freelancer.IsArchived = false;
            await _repository.UpdateAsync(freelancer);
        }
    }
}