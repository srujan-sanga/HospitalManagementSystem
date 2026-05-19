using HospitalManagementSystem.Models;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Web;

namespace HospitalManagementSystem.Models
{
    public class HospitalDbContext:DbContext
    {
        public HospitalDbContext():base("name=mySqlCon")
        {
            
        }
        public virtual DbSet<Doctor> Doctors { get; set; }
        public virtual DbSet<Patient> Patients { get; set; }
       
        public virtual DbSet<PatientStatus> PatientsStatus { get; set; }    

    }
}