using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Security.Policy;
using System.Web;

namespace HospitalModels.HospitalModels
{
    
    public class Appointment
    {
        [Key]
        public int AppointmentId { get; set; }
        [Required(ErrorMessage = "Appointmant Date Required")]
        [DisplayFormat(ApplyFormatInEditMode = true, DataFormatString = "{0:dd/MM/yyyy}")]
        public DateTime? AppointmentDate { get; set; }
        [Required]
        public string TimeSlot { get; set; }
        [ForeignKey("Patient")]
        [Required]
        public string PatientId { get; set; }
        [Required]
        public string Disease { get; set; }
        [ForeignKey("Doctor")]
        [Required]
        public string DoctorId { get; set; }
        [Required]
        public string Status { get; set; }

        public virtual Doctor Doctor { get; set; }
        public virtual Patient Patient { get; set; }

        public virtual ICollection<Payment> Payments { get; set; }
    }
}