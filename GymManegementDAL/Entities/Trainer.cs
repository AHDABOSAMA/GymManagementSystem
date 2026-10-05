using GymManegementDAL.Entities.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymManegementDAL.Entities
{
    internal class Trainer : GYmUser
    {
        public Specialties Specialties { get; set; }
        public ICollection <Session> TrainerSessions { get; set; } = null!;
    }
}
