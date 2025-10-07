using GymManagementDAL.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymManagementDAL.Repositories.Interfaces
{
    public interface IMembershipRepository
    {

        // GetAll
        IEnumerable<Membership> GetAll();

        // Get By Id
        Membership? GetById(int Id);

        // Add
        int Add(Membership membership);

        // Update
        int Update(Membership membership);
        // Delete
        int Delete(int Id);


    }
}
