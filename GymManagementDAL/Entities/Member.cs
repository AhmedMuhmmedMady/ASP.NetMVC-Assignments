using GymManagementDAL.Data.Contexts;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using GymManagementDAL.Repositories.Classes;

namespace GymManagementDAL.Entities
{
    public class Member : GymUser
    {
        // JoinDate = createdAt of BaseEntity
        public string? Photo { get; set; }

        #region RelationShips

        #region Member - HealthRecord 
        public HealthRecord HealthRecord { get; set; } = null!;
        #endregion

        #region Memebr - MemberShip
        public ICollection<MemberShip> MemberShips { get; set; } = null!;
        #endregion

        #region Memebr - MemberSession
        public ICollection<MemberSession> MemebrSessions { get; set; } = null!;
        #endregion

        #endregion
    }
}