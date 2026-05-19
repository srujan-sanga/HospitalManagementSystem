using HospitalManagementSystem.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Web;

namespace HospitalManagementSystem.Models
{
    //POCC - plain old clr classes
    [Table("doctor_details")]
    public class Doctor
    {
        [Key]
        [RegularExpression(@"DOC[0-9]{5}",ErrorMessage ="Doctor Id is Invalid")]

        public string Id { get; set; }
        [Required(ErrorMessage ="Name is Required")]
        public string Name { get; set; }
        [Required(ErrorMessage ="Specialization is must")]
        public string Specialization { get; set; }

        public string DoctorPhone { get; set; }
        public string DoctorGender { get; set; }

        public int DoctorAge { get; set; }
        public virtual ICollection<Patient> Patients { get; set; } // Collection navigation property
    }
}

