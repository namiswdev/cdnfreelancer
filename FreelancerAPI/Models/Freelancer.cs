namespace FreelancerAPI.Models
{
    public class Freelancer
    {
        public int Id { get; set; }
        public required string Name { get; set; }
        public required string Email { get; set; }
        public required string Skills { get; set; }
        public decimal HourlyRate { get; set; }
        public required string PhoneNumber { get; set; }
        public required string Location { get; set; }
        public required string ProfileDescription { get; set; }
        public DateTime RegisteredDate { get; set; }
        public bool IsArchived { get; set; }
    }
}