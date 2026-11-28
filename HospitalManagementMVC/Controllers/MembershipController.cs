using DAL.Data;
using DAL.Model;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace HospitalManagementMVC.Controllers
{
    public class MembershipController : Controller
    {

        private readonly IRepository _repository;

        public MembershipController(IRepository repository)
        {
            _repository = repository;
        }


        [HttpGet]
        public IActionResult RegisterForMembership()
        {
            return View();
        }
        
        [HttpPost]
        public async Task<IActionResult> RegisterForMembership(PatientInfoDetail pObj)
        {

           if(ModelState.IsValid)
            {

             
             var status = await   _repository.RegisterForMembership(pObj);
                
                return RedirectToAction("Index");
            }
            return View();
        }

        public IActionResult CancelMembership()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> CancelMembership(int registrationId)
        {
            var status = await _repository.CancelMembership(registrationId);
            if (status)
            {
                return RedirectToAction("Index");
            }
            else
            {
                //ModelState.AddModelError("", "Failed to cancel membership. Please check the registration ID.");
                return View();
            }
        }

        [HttpGet]
        public  IActionResult UpdateEmail()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> UpdateEmail(int registrationId, string email)
        {
            var status = await _repository.UpdateEmail(registrationId, email);
            if (status)
            {
                return RedirectToAction("Index");
            }
            else
            {
                //ModelState.AddModelError("", "Failed to update email. Please check the registration ID.");
                return View();
            }
        }

        public async Task<IActionResult> Index()
        {
            var details = await _repository.GetPatientInfoDetails();

            return View(details);
        }
    }
}
