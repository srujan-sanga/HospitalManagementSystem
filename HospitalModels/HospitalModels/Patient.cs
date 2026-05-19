using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace HospitalModels.HospitalModels
{
    public class Patient
    {
        [Key]
        public string Id { get; set; }
        [Required(ErrorMessage ="Name is Required")]
        public string Name { get; set; }
        //[Required(ErrorMessage ="Description is Needed")]
       /* public string Description { get; set; }
        [Required]
        public string RecommendedSpecialization { get; set; }
        [Required]
        public string Symptoms { get; set; }*/
        [Required]
        public int PatientAge { get; set; }
        [Required]
        public string PatientGender { get; set; }
        [Required]
        public string PatientPhone { get; set; }

        public virtual ICollection<Appointment>  Appointments { get; set; }
        public virtual ICollection<DiagnosisReport> DiagnosisReports { get; set; }
    }
}