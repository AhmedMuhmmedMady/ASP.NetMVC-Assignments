using GymManagementDAL.Data.Contexts;
using GymManagementDAL.Entities;
using GymManagementDAL.Repositories.Interfaces;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymManagementDAL.Repositories.Classes
{
    public class MemberRepository : IMemberRepository
    {
        //// Method 1
        //public GymDbContext dbContext { get; set; } = new GymDbContext();
        //private readonly GymDbContext _dbContext = new GymDbContext();

        // Method 2
        private readonly GymDbContext _dbContext;
        public MemberRepository(GymDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public int Add(Member member)
        {
            _dbContext.Members.Add(member);
            return _dbContext.SaveChanges();
        }

        public int Delete(int id)
        {
            var member = _dbContext.Members.Find(id);

            if (member is null) return 0;

            _dbContext.Remove(member);
            return _dbContext.SaveChanges();
        }
        public int Update(Member member)
        {
            _dbContext.Members.Update(member);
            return _dbContext.SaveChanges();
        }
        public Member? GetById(int id) => _dbContext.Members.Find(id);


        public IEnumerable<Member> GettAll() => _dbContext.Members.ToList();
    }
}