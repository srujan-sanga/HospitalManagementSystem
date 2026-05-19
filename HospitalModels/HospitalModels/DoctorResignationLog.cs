using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HospitalModels.HospitalModels
{
    public class DoctorResignationLog
    {
        [Key]
        public int Id { get; set; }
        public string DoctorId { get; set; }
        public string DoctorName { get; set;}
        public string Reason { get; set; }
        public string Specialization { get; set; }
        public string Status { get; set; }
    }
}
