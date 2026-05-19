using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Web;

namespace HospitalsManagementSystem.Models
{
    public class DiagnosisReport
    {
        [Key]
        public int ReportId { get; set; }
        [ForeignKey("Patient")]
        public string PatientId { get; set; }
        [ForeignKey("Doctor")]
        public string DoctorId { get; set; }
        [Required]
        public DateTime Date { get; set; }
        [Required]
        public string Symptoms { get; set; }
        [Required]
        public string Advices { get; set; }
        [Required]
        public string Prescribed_Medicines { get; set; }
        [Required]
        public DateTime ReviewDate { get; set; }
        [Required]
        public string status { get; set; }

        public virtual Doctor Doctor { get; set; }
        public virtual Patient Patient { get; set; }
    }
}