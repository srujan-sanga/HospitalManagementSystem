using HospitalManagementSystem.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Web;

namespace HospitalManagementSystem.Models
{
    public class Patient
    {

        [Key]
        [RegularExpression("ADOAPAT[0-9]{4}",ErrorMessage ="Patient Id is not Valid..")]
        
        public string Id { get; set; }
        [Required(ErrorMessage = "Name is Required")]
        public string Name { get; set; }

        public string DiseaseSymptoms { get; set; }

        public string RecommendedSpecialization { get; set; }

        public int PatientAge { get; set; }
        [Required]

        public string PatientGender { get; set; }
        [Required]
        public string PatientDescription { get; set; }
        [Required]
        public string PatientPhone { get; set; }

        [DisplayFormat(ApplyFormatInEditMode = true, DataFormatString = "{0:dd/MM/yyyy}")]
        //[DataType(DataType.Date)]
        //public DateTime Appointment { get; set; }
        public DateTime? Appointment { get; set; }
        [ForeignKey("Doctor")]
        public string ConsultedDoctorId { get; set; }

        
        //[ForeignKey("ConsultedDoctorId")]
        public virtual Doctor Doctor { get; set; }  // Reference navigation property 

    }
}

