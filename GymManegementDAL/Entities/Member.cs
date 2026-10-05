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

        #region RelationShips
        #region Memper - HealthRecord
        public HealthRecord HealthRecord { get; set; } = null!;
        #endregion
        #region Member - Membership
        public ICollection<Membership> Memberships { get; set; } = null!;
        #endregion
        #region Member - MemberSession
        public ICollection<MemberSession> MemberSessions { get; set; } = null!;
        #endregion
        #endregion
    }
}
