using GymManagementDAL.Data.Contexts;
using GymManagementDAL.Entities;
using GymManagementDAL.Repositories.Interfaces;
using System.Collections.Generic;
using System.Linq;

namespace GymManagementDAL.Repositories.Classes
{
    internal class MemberSessionRepository : IMemberSessionRepository
    {
        private readonly GymDbContext _dbContext;
        public MemberSessionRepository(GymDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public IEnumerable<MemberSession> GetAll() => _dbContext.MemberSessions.ToList();
        public MemberSession? GetById(int id) => _dbContext.MemberSessions.Find(id);

        public int Add(MemberSession session)
        {
            _dbContext.MemberSessions.Add(session);
            return _dbContext.SaveChanges();
        }

        public int Update(MemberSession session)
        {
            _dbContext.MemberSessions.Update(session);
            return _dbContext.SaveChanges();
        }

        public int Delete(int id)
        {
            var session = _dbContext.MemberSessions.Find(id);
            if (session == null) return 0;

            _dbContext.MemberSessions.Remove(session);
            return _dbContext.SaveChanges();
        }
    }
}
