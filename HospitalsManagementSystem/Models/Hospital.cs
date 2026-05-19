using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Web;

namespace HospitalsManagementSystem.Models
{
    public class Hospital
    {
       [Key]
       [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
       public int Id { get; set; }
       [Required(ErrorMessage ="Hospital Name is Required")]
       public string Name { get; set; }
       [Required(ErrorMessage ="Hospital Address is Required")]
       public string Address { get; set; }
       [Required(ErrorMessage = "Hospital Located city is Required")]
       public string City { get; set; }
       [Required(ErrorMessage = "Hospital Located State is Required")]
       public string State { get; set; }
       public virtual ICollection<Doctor> Doctors { get; set; }
    }
}