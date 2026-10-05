using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymManegementDAL.Entities
{
    internal class Member : GYmUser
    {
        //JoinedDate == CreatedAt of BaseEntity
        public string? Photo { get; set; }
    }
}
