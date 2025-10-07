using GymManagementDAL.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymManagementDAL.Repositories.Interfaces
{
    public interface IHelthRecordRepository
    {

        // GetAll
        IEnumerable<HealthRecord> GetAll();

        // Get By Id
        HealthRecord? GetById(int Id);

        // Add
        int Add(HealthRecord healthRecord);

        // Update
        int Update(HealthRecord healthRecord);
        // Delete
        int Delete(int Id);

    }
}
