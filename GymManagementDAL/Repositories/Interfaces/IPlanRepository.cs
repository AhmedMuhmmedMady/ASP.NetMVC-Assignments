using GymManagementDAL.Entities;
using System.Collections.Generic;

namespace GymManagementDAL.Repositories.Interfaces
{
    internal interface IPlanRepository
    {
        IEnumerable<Plan> GetAll();
        Plan? GetById(int id);
        int Update(Plan plan);
    }
}
