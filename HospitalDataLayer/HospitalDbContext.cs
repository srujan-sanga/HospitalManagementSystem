using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using HospitalModels.HospitalModels;
using System.Data.Entity.Core.Common;


namespace HospitalDataLayer
{
    public class HospitalDbContext:DbContext
    {
        public HospitalDbContext() : base("hospitalcon")
        {
            //System.Data.Entity.SqlServer.SqlProviderServices.Instance.InitializeProvider(this);
        }


        public virtual DbSet<Admin> Admins { get; set; }
        public virtual DbSet<Appointment> Appointments { get; set; }
        public virtual DbSet<DiagnosisReport> DiagnosisReports { get; set; }
        public virtual DbSet<Doctor> Doctors { get; set; }
        public virtual DbSet<Hospital> Hospitals { get; set; }
        public virtual DbSet<Login> Logins { get; set; }
        public virtual DbSet<Patient> Patients { get; set; }
        public virtual DbSet<Payment> Payments { get; set; }

        public virtual DbSet<UserImage> UserImages { get; set; }

        public virtual DbSet<DoctorResignationLog> DoctorResignationLogs { get; set; }

        //public virtual DbSet<Booking> Bookings { get; set; }
    }
}
