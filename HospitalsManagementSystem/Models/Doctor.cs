using Microsoft.SqlServer.Server;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Web;

namespace HospitalsManagementSystem.Models
{
    public class Doctor
    {
        [Key]
        public string Id { get; set; }
        [Required(ErrorMessage ="Name Required")]
        public string Name { get; set; }
        [Required(ErrorMessage = "Specialization Required")]
        public string Specialization { get; set; }
        [Required(ErrorMessage ="Phone Number Required")]
        public string Doctorphone { get; set; }
        [Required(ErrorMessage ="Doctor Gender Must be Specified")]
        public string DoctorGender { get; set; }
        [Required(ErrorMessage ="Doctor Age Must be Specified")]
        public int DoctorAge { get; set; }
        [ForeignKey("Hospital"),Required(ErrorMessage ="Hospital Id of your working Hospital is necessary")]
        public int HospitalId { get; set; }
        public virtual Hospital Hospital { get; set; } 
        public virtual ICollection<Appointment> Appointments { get; set; }

        public virtual ICollection<DiagnosisReport> DiagnosisReports {  get; set; }
    }
}