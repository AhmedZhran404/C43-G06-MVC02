using GymManagementDAL.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymManagementDAL.Repositories.Interfaces
{
    public interface IMemberSessionsRepository
    {

        // GetAll
        IEnumerable<MemberSession> GetAll();

        // Get By Id
        MemberSession? GetById(int Id);

        // Add
        int Add(MemberSession memberSession);

        // Update
        int Update(MemberSession memberSession);
        // Delete
        int Delete(int Id);

    }
}
