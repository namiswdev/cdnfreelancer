namespace FreelancerAPI.Domain.Interfaces
{
    public interface IFreelancerRepository
    {
        Task<IEnumerable<Models.Freelancer>> GetAllAsync();
        Task<Models.Freelancer?> GetByIdAsync(int id);
        Task<IEnumerable<Models.Freelancer>> SearchAsync(string? name, string? email);
        Task<Models.Freelancer> AddAsync(Models.Freelancer freelancer);
        Task UpdateAsync(Models.Freelancer freelancer);
        Task DeleteAsync(int id);
        Task<bool> ExistsAsync(int id);
    }
}