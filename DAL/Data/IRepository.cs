using DAL.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL.Data
{
    public interface IRepository
    {

         Task<bool> RegisterForMembership(PatientInfoDetail pObj);
         Task<bool>CancelMembership(int registrationId);
        Task<bool> UpdateEmail(int registrationId, string email);
        Task<IEnumerable<PatientInfoDetail>> GetPatientInfoDetails();
    }
}
