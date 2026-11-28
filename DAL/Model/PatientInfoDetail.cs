using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Security.Principal;
using System.Text;
using System.Threading.Tasks;

namespace DAL.Model
{
    public class PatientInfoDetail
    {
        [Key]
        public int RegistrationID { get; set; }


        [Required]
        [MaxLength(25)]
        [RegularExpression("^[a-zA-Z ]+$", ErrorMessage = "Patient name can only contain letters and spaces." )]
        public string PatientName { get; set; }
        
        [Required]
        public int Age { get; set; }

        [Required]
        [MaxLength(10)]
        public string Gender{get;set;}

        [Required]
        [MaxLength(4)]
        public string BloodGroup {  get; set; }

        [Required]
        [MaxLength(10)]
        [Phone]
       public string ContactNumber { get; set; }



        [Required]
        [MaxLength(30)]
        [EmailAddress]
        public string EmailID { get; set; }
    }
}
