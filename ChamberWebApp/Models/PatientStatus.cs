using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace HospitalManagementSystem.Models
{
    [Table("patient_status")]
    public class PatientStatus
    {
        [Key]
        
        public int Id { get; set; }
        [Required]
        public string Status { get; set; }

        public string PatientId { get; set; }
        
    }
}