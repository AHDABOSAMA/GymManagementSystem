using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymManegementDAL.Entities
{
    internal class Plan : BaseEntity
    {
        #region Properties
        public string Name { get; set; } = null!;
        public string Discreption { get; set; } = null!;
        public int DurationInDays { get; set; }
        public decimal Price { get; set; }
        public bool IsActive { get; set; }
        #endregion
        #region Relations
        #region Plan - Membership
        public ICollection<Membership> PlanMemper { get; set; } = null!; 
        #endregion
        #endregion
    }
}
