using CommonLayer.HospitalModels;

using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Data.SqlClient;
using System.Linq;
using System.Web;

namespace DatabaseLayer.DataBaseContext
{
    public class HospitalDbContext:DbContext
    {
        public HospitalDbContext():base("hospitalcon")
        {
            
        }

        public virtual DbSet<Admin> Admins { get; set; }
        public virtual DbSet<Appointment> Appointments { get; set; }
        public virtual DbSet<DiagnosisReport> DiagnosisReports { get; set; }
        public virtual DbSet<Doctor> Doctors { get; set; }
        public virtual DbSet<Hospital> Hospitals { get; set; }
        public virtual DbSet<Login> Logins { get; set; }
        public virtual DbSet<Patient> Patients { get; set; }
        public virtual DbSet<Payment> Payments { get; set; }

        //public virtual DbSet<Booking> Bookings { get; set; }
    }
}