using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HospitalModels.HospitalModels
{
    public class UserImage
    {
        [Key]
        public string ImageId { get; set; }
        public string ImagePath { get; set; }
    }
}
