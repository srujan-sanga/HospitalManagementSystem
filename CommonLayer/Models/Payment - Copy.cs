using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace HospitalsManagementSystem.Models
{
    public class Payment
    {
        [Key]
        public string TransactionId { get; set; }
        [Required(ErrorMessage ="Appointmant Date Required")]
        [DisplayFormat(ApplyFormatInEditMode = true, DataFormatString = "{0:dd/MM/yyyy}")]
        public DateTime TransactionDate { get; set; }
        [Required]
        public string patientId { get; set; }
        public double NetAmount { get; set; }
        [Required]
        public string Status { get; set; }
    }
}