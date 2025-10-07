using GymManagementDAL.Data.Contexts;
using GymManagementDAL.Entities;
using GymManagementDAL.Repositories.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymManagementDAL.Repositories.Classes
{
    internal class MembershipRepository : IMembershipRepository
    {

        private readonly GymDbContext _dbContext;
        public MembershipRepository(GymDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public int Add(Membership membership)
        {
            _dbContext.Memberships.Add(membership);
            return _dbContext.SaveChanges();
        }

        public int Delete(int Id)
        {
            var membership = _dbContext.Memberships.Find(Id);

            if (membership is null) return 0;

            _dbContext.Memberships.Remove(membership);
            return _dbContext.SaveChanges();
        }

        public IEnumerable<Membership> GetAll() => _dbContext.Memberships.ToList();

        public Membership? GetById(int Id) => _dbContext.Memberships.Find(Id);

        public int Update(Membership membership)
        {
            _dbContext.Memberships.Update(membership);
            return _dbContext.SaveChanges();
        }

    }
}
