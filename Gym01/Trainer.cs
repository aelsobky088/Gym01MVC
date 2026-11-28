using System;
using System.Collections.Generic;
using System.Text;

namespace Gym01
{
    public class Trainer : GymUser
    {
        public DateTime HireDate { get; set; }
        public Specialties Specialties { get; set; }

        public ICollection<Session> Sessions { get; set; } = new HashSet<Session>();
    }
}
