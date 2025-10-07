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
    public class HelthRecordRepository : IHelthRecordRepository
    {

        private readonly GymDbContext _dbContext;
        public HelthRecordRepository(GymDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public int Add(HealthRecord HealthRecord)
        {
            _dbContext.HealthRecords.Add(HealthRecord);
            return _dbContext.SaveChanges();
        }

        public int Delete(int Id)
        {
            var HealthRecord = _dbContext.HealthRecords.Find(Id);

            if (HealthRecord is null) return 0;

            _dbContext.HealthRecords.Remove(HealthRecord);
            return _dbContext.SaveChanges();
        }

        public IEnumerable<HealthRecord> GetAll() => _dbContext.HealthRecords.ToList();

        public HealthRecord? GetById(int Id) => _dbContext.HealthRecords.Find(Id);

        public int Update(HealthRecord HealthRecord)
        {
            _dbContext.HealthRecords.Update(HealthRecord);
            return _dbContext.SaveChanges();
        }

    }
}
