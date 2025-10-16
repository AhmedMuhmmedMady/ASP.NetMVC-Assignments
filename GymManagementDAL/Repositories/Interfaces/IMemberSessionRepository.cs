using GymManagementDAL.Entities;
using System.Collections.Generic;

namespace GymManagementDAL.Repositories.Interfaces
{
    internal interface IMemberSessionRepository
    {
        IEnumerable<MemberSession> GetAll();
        MemberSession? GetById(int id);
        int Add(MemberSession session);
        int Update(MemberSession session);
        int Delete(int id);
    }
}
