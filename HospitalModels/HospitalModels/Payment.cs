using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Web;

namespace HospitalModels.HospitalModels
{
    public class Payment
    {
        [Key]
        public string TransactionId { get; set; }
        [Required(ErrorMessage ="Transaction Date Required")]
        [DisplayFormat(ApplyFormatInEditMode = true, DataFormatString = "{0:dd/MM/yyyy}")]
        public DateTime TransactionDate { get; set; }
        [Required]
        public string patientId { get; set; }

        [ForeignKey("Appointment")]
        public int AppointmentId {  get; set; }
        public double NetAmount { get; set; }
        [Required]
        public string Status { get; set; }

        public virtual Appointment Appointment { get; set; }
    }
}