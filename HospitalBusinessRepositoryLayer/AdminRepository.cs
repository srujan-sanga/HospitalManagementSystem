using HospitalDataLayer;
using HospitalModels.HospitalModels;
using InterfaceLayer;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Policy;
using System.Text;
using System.Threading.Tasks;

namespace HospitalBusinessRepositoryLayer
{
    public class AdminRepository : IAdmin
    {
        HospitalDbContext context = new HospitalDbContext();
        public List<Doctor> GetAllDoctors()
        {
            return context.Doctors.ToList();
        }
        public List<Doctor> FindDoctor(string item)
        {
            List<Doctor> list = new List<Doctor>();
            if (context.Doctors.Where(m => m.Specialization == item).ToList().Count() > 0)
            {
                list = context.Doctors.Where(m => m.Specialization == item).ToList();
            }
            else if (context.Doctors.Where(m => m.Id == item).ToList().Count() > 0)
            {
                list = context.Doctors.Where(m => m.Id == item).ToList();
            }
            else 
            { 
                list = context.Doctors.Where(m => m.Name == item).ToList();
            }
            return list;
        }
        public bool AddDoctor(Doctor doctor)
        {
            bool result = false;
            if (doctor != null)
            {
                context.Doctors.Add(doctor);
                int r = context.SaveChanges();
                if (r > 0)
                {
                    result = true;
                }
            }

            return result;
        }

        public bool DeleteDoctor(string DoctorId)
        {
            bool result = false;
            Doctor doctor = context.Doctors.Find(DoctorId);
            if (doctor != null)
            {
                Appointment appointment = context.Appointments.Where(m => m.DoctorId == DoctorId).FirstOrDefault();
                DiagnosisReport diagnosisReport = context.DiagnosisReports.Where(m => m.DoctorId==DoctorId).FirstOrDefault();
                if (appointment == null && diagnosisReport == null) 
                {
                    List<DoctorResignationLog> list = context.DoctorResignationLogs.Where(m => m.DoctorId == DoctorId).ToList();
                    list[0].Status = "Approved";
                    context.SaveChanges();
                    context.Doctors.Remove(doctor);
                    int r = context.SaveChanges();
                    if (r > 0)
                    {
                        Login login = context.Logins.Find(DoctorId);
                        UserImage ui = context.UserImages.Find(DoctorId);
                        context.Logins.Remove(login);
                        context.UserImages.Remove(ui);
                        context.SaveChanges();
                        result = true;
                    }
                }
                
            }

            return result;
        }

        public bool UpdateDoctor(Doctor doctor)
        {
            bool result = false;
            if (doctor != null)
            {
                string Id = doctor.Id;
                Doctor UpdatingDoctor = context.Doctors.Find(Id);
                if (UpdatingDoctor != null)
                {
                    UpdatingDoctor.Name = doctor.Name;
                    UpdatingDoctor.Specialization = doctor.Specialization;
                    UpdatingDoctor.Doctorphone = doctor.Doctorphone;
                }
            }
            return result;
        }
        public List<Doctor> GetDoctorsByHospital(int HospitalId) 
        {
            List<Doctor> list = context.Doctors.Where(d => d.HospitalId == HospitalId).ToList();
            return list;
        }

        public bool ChangeAdminPassword(string AdminId, string newPassword, string oldPassword)
        {
            bool result = false;
            if (AdminId != null)
            {
                Login login = context.Logins.Find(AdminId);
                if (login != null)
                {
                    if (login.Password == Convert.ToBase64String(Encoding.UTF8.GetBytes(oldPassword)))
                    {
                        login.Password = Convert.ToBase64String(Encoding.UTF8.GetBytes(newPassword));
                        int r = context.SaveChanges();
                        if (r > 0)
                        {
                            result = true;
                        }
                    }
                    else
                    {
                        System.Web.HttpContext.Current.Session.Add("passwordMismatch", "Old password doesnt match the password you have entered as old password");
                        return false;
                    }
                }

            }
            return result;
        }

        public Admin ViewDetails(string AdminId)
        {
            Admin admin = context.Admins.Find(AdminId);
            return admin;
        }


        public bool Edit(string AdminId, Admin Updated)
        {
            bool result = false;
            if (AdminId != null)
            {
                Admin Existing = context.Admins.Find(AdminId);
                if (Existing != null)
                {
                    Existing.AdminName = Updated.AdminName;
                    
                    if (context.SaveChanges() > 0)
                    {
                        result = true;
                    }
                }
            }
            return result;
        }
        public Admin Find(string id)
        {
         return context.Admins.Find(id);
        }

        public List<DoctorResignationLog> GetAllDoctorLogs() 
        {
            return context.DoctorResignationLogs.ToList();
        }

        public List<Payment> SeeAllPayments() 
        {
            return context.Payments.ToList();
        }
        public List<Patient> SeeAllPatients() 
        {
            return context.Patients.ToList();
        }
        public List<Doctor> SeeAllDoctors() 
        {
            return context.Doctors.ToList();
        }

        public List<Patient> FindPatientsByHospital(int id) 
        {
            List<Patient> list = context.Patients.Where(m => m.Appointments.Any(n => n.Doctor.HospitalId == id)).ToList();
            return list;
            

        }
        public List<Doctor> FindDoctorsByHospital(int id) 
        {
            return context.Doctors.Where(m => m.HospitalId == id).ToList();
        }
    }

}
