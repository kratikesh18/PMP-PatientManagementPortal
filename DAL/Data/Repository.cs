using DAL.Model;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL.Data
{
    public class Repository : IRepository
    {

        private readonly HospitalAppDbContext _context;

        public Repository(HospitalAppDbContext context)
        {
           _context = context;
        }
        
        public async Task<bool> CancelMembership(int registrationId)
        {
            var membership = await _context.PatientInfoDetails.FirstOrDefaultAsync(p => p.RegistrationID == registrationId);

            if (membership != null)
            {
                _context.Remove(membership);
                await _context.SaveChangesAsync();
                return true;
            }
            return false;
        }

        public async Task<IEnumerable<PatientInfoDetail>> GetPatientInfoDetails()
        {
            var patientDetails = await _context.PatientInfoDetails.ToListAsync();
            return patientDetails;
        }

        public async Task<bool> RegisterForMembership(PatientInfoDetail pObj)
        {
            await _context.PatientInfoDetails.AddAsync(pObj);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> UpdateEmail(int registrationId, string emailId)
        {
            var membership = await _context.PatientInfoDetails.FirstOrDefaultAsync(p => p.RegistrationID == registrationId);


            if (membership != null)
            {
                membership.EmailID = emailId;
                await _context.SaveChangesAsync();
                return true;
            }

            return false;
        }
    }
}
