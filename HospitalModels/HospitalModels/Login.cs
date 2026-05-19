using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace HospitalModels.HospitalModels
{
    public class Login
    {
        [Key]
        public string LoginId { get; set; }
        /*        [RegularExpression("(?=.*[A-Z])(?=.*[a-z])(?=.*\\d)(?=.*[@$!%*?&])[A-Za-z\\d@$!%*?&]{8,16}", ErrorMessage ="Password must be between 8 to 16 characters and must include one UpperCase one LowerCase and one Number and One Special Character")]
        */
        [Required] 
        public string Password { get; set; }
        [Required]
        public string Role { get; set; }

        public DateTime? CreatedAt { get; set; }

        public int? LoginCount { get; set; }
    }
}