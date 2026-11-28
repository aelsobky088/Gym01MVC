using System.ComponentModel.DataAnnotations.Schema;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Gym01
{
    public class Member : GymUser
    {
        public string? Photo { get; set; }
        public ICollection<Membership> Memberships { get; set; } = new HashSet<Membership>();
    }
}
