using GymManagementDAL.Entities;
using System.Collections.Generic;

namespace GymManagementDAL.Repositories.Interfaces
{
    internal interface IMemberShipRepository
    {
        IEnumerable<MemberShip> GetAll();
        MemberShip? GetById(int id);
        int Add(MemberShip membership);
        int Update(MemberShip membership);
        int Delete(int id);
    }
}
