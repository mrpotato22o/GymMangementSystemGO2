using GymMangementSystemGO2.Entities;
using GymMangementSystemGO2.Entities.Enums;


namespace GymManagementSystemG02.Entities
{
    // Table
    public class Member : GymUser
    {
       

        public DateTime JoinDate { get; set; }

        public string? Photo { get; set; }

        public ICollection<Membership> Plan { get; set; }

    }
}
