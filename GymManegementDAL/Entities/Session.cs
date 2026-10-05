using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymManegementDAL.Entities
{
    internal class Session : BaseEntity
    {
        #region Properties
        public string Discribtion { get; set; } = null!;
        public int Capacity { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndtDate { get; set; }
        #endregion

        #region Relationships
        #region session - Category
        public int CategoryId { get; set; }
        public Category SessionCategory { get; set; } = null!;

        #endregion
        #region Session - Trainer
        public int TrainerId { get; set; }
        public Trainer SessionTrainer { get; set; } = null!;
        #endregion
        #region Session - MemberSession
        public ICollection<MemberSession> SessionMempers { get; set; }
        #endregion
        #endregion

    }
}
