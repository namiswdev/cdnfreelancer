using System.Collections.Generic;

namespace FreelancerAPI.Models
{
    public class User
    {
        public int Id { get; set; }
        public required string Username { get; set; }
        public required string Email { get; set; }
        public required string PhoneNumber { get; set; }
        
        // Navigation properties
        public virtual ICollection<UserSkillset> Skillsets { get; set; }
        public virtual ICollection<UserHobby> Hobbies { get; set; }

        public User()
        {
            Skillsets = new List<UserSkillset>();
            Hobbies = new List<UserHobby>();
        }
    }

    public class Skillset
    {
        public int Id { get; set; }
        public required string Name { get; set; }
        
        // Navigation property
        public virtual ICollection<UserSkillset> Users { get; set; }

        public Skillset()
        {
            Users = new List<UserSkillset>();
        }
    }

    public class UserSkillset
    {
        public int UserId { get; set; }
        public int SkillsetId { get; set; }
        
        // Navigation properties
        public required virtual User User { get; set; }
        public required virtual Skillset Skillset { get; set; }
    }

    public class Hobby
    {
        public int Id { get; set; }
        public required string Name { get; set; }
        
        // Navigation property
        public virtual ICollection<UserHobby> Users { get; set; }

        public Hobby()
        {
            Users = new List<UserHobby>();
        }
    }

    public class UserHobby
    {
        public int UserId { get; set; }
        public int HobbyId { get; set; }
        
        // Navigation properties
        public required virtual User User { get; set; }
        public required virtual Hobby Hobby { get; set; }
    }
}