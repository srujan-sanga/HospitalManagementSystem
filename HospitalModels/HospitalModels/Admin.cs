using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace HospitalModels.HospitalModels
{
    public class Admin
    {
        [Key]
        public string AdminId { get; set; }
        [Required]
        public string AdminName { get; set; }

        
    }
}