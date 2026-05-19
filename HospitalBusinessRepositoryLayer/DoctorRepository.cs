using HospitalDataLayer;
using HospitalModels.HospitalModels;
using InterfaceLayer;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Runtime.InteropServices.WindowsRuntime;
using System.Text;
using System.Threading.Tasks;

namespace HospitalBusinessRepositoryLayer
{
    public class DoctorRepository:IDoctor
    {
        HospitalDbContext context = new HospitalDbContext();
        public List<Patient> GetAllPatients(string DoctorId) 
        {
            return context.Patients.ToList();
        }
        public List<Appointment> ShowAppointments(string DoctorId,DateTime? SelectedDate) 
        {
            return context.Appointments.Where(m=>m.DoctorId==DoctorId && (m.AppointmentDate==SelectedDate) && m.Status.ToLower()!="report generated").ToList();
        }
        public bool DeleteAppointment(int AppointmentId) 
        {
            bool result = false;
            Appointment appointment = context.Appointments.Find(AppointmentId);
            if (appointment != null)
            {
                context.Appointments.Remove(appointment);
                int r = context.SaveChanges();
                if (r > 0)
                {
                    result = true;
                }
                else 
                {
                    result = false;
                }
            }
            else 
            {
                result = false;
            }
            return result;
        }
        public bool UpdateAppointmentStatus(string status,int AppointmentId)
        {
            bool result = false;
            Appointment appointment = context.Appointments.Find(AppointmentId);
            if (appointment != null)
            {
                appointment.Status = status;
                int r = context.SaveChanges();
                if (r > 0)
                {
                    result = true;
                }
                result = false;
            }
            else 
            {
                result = false;
            }

            return result;
        }

        public bool GeneratePatientDiagnosisReport(DiagnosisReport diagnosisReport)
        {
            bool result = false;
            if (diagnosisReport != null) 
            {
                int AppointId = diagnosisReport.ApppointmentId;
                Appointment appointment = context.Appointments.Find(AppointId);
                if (appointment != null) { appointment.Status = "Report Generated"; context.SaveChanges(); }
                context.DiagnosisReports.Add(diagnosisReport);
                int r = context.SaveChanges();
                if (r > 0)
                {
                    result = true;
                }
                else
                {
                    result = false;
                }
            }
            
            return result;
        }

        public bool UpdatePatientDiagnosisReport(DiagnosisReport diagnosisReport)
        {
            bool result = false;
            if (diagnosisReport != null)
            {
                int Id = diagnosisReport.ReportId;
                if (Id != 0)
                {
                    DiagnosisReport diagnosisReport1 = context.DiagnosisReports.Find(Id);
                    if (diagnosisReport1 != null)
                    {
                        diagnosisReport1.Advices = diagnosisReport.Advices;
                        diagnosisReport1.Prescribed_Medicines = diagnosisReport.Prescribed_Medicines;
                        diagnosisReport1.ReviewDate = diagnosisReport.ReviewDate;
                        diagnosisReport1.status = diagnosisReport.status;

                    }
                    int r = context.SaveChanges();
                    if (r > 0)
                    {
                        result = true;
                    }
                    else
                    {
                        result = false;
                    }
                }
            }
            return result;
        }

        public bool CheckPayment(string PaymentId) 
        {
            bool result = false;
            Payment p = context.Payments.Find(PaymentId);
            if (p.Status.ToLower() == "paid" || p.Status.ToLower() == "govt health card applicable") 
            {
                result = true;
            }
            return result;
        }

        public bool ChangeDoctorPassword(string DoctorId, string newPassword, string oldPassword)
        {
            bool result = false;
            if (DoctorId != null)
            {
                Login login = context.Logins.Find(DoctorId);
                if (login != null)
                {
                    if (login.Password == oldPassword)
                    {
                        login.Password = newPassword;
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

        public Doctor ViewDetails(string DocId) 
        {
            Doctor doc = context.Doctors.Find(DocId);
            return doc;
        }

        public List<Appointment> ViewConsultedPatients(string DocId) 
        {
            List<Appointment> list = context.Appointments.Where(m => m.DoctorId == DocId && m.Status.ToLower() != "generated report").ToList();
            return list;
        }

        public Doctor Find(string id) 
        {
            return context.Doctors.Find(id);
        }

        public bool Edit(string DocId, Doctor Updated) 
        {
            bool result = false;
            if (Updated != null) 
            {
                Doctor Existing = context.Doctors.Find(DocId);
                if (Existing != null) 
                {
                    Existing.Doctorphone = Updated.Doctorphone;
                    Existing.Name = Updated.Name;
                    if (context.SaveChanges() > 0) 
                    {
                        result = true;
                    }
                }
            }
            return result;
        }

        public bool Resign(string currentId,string reason) 
        {
            bool result = false;
            Doctor doctor = context.Doctors.Find(currentId); 
            if (doctor != null) 
            {
                DoctorResignationLog drl = new DoctorResignationLog() {
                    DoctorId= doctor.Id,
                    DoctorName= doctor.Name,
                    Reason = reason,
                    Specialization = doctor.Specialization,
                    Status="Applied"
                };

                context.DoctorResignationLogs.Add(drl);
                if (context.SaveChanges() > 0) 
                {
                    result = true;
                }
            }
            return result;
        }

        public bool CancelResignation(string currentId)
        {
            bool result = false;
            DoctorResignationLog drl = context.DoctorResignationLogs.Where(m => m.DoctorId == currentId && m.Status == "Applied").FirstOrDefault();
            if (drl != null) 
            {
                context.DoctorResignationLogs.Remove(drl);
                if (context.SaveChanges() > 0) 
                {
                    result = true;
                }
            }
            return result;
        }

        public List<Appointment> GetAllAppointments(string DocId) 
        {
            return context.Appointments.Where(m => m.DoctorId == DocId).ToList();
        }
    }
}
