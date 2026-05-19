using HospitalDataLayer;
using HospitalModels.HospitalModels;
using InterfaceLayer;
using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel.Design;
using System.Diagnostics.Eventing.Reader;
using System.Linq;
using System.Net.Http;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Xml.XPath;
using System.Web;
using System.Data.Entity;
using HospitalDataLayer.Migrations;
using System.Security.Policy;
using System.Globalization;
using System.Runtime.InteropServices.WindowsRuntime;

namespace HospitalBusinessRepositoryLayer
{
    public class PatientRepository : IPatient
    {


        HospitalDbContext context = new HospitalDbContext();

       

        public bool AddAppointment(Appointment appointment)
        {
            bool result = false;
            if (appointment != null)
            {
                context.Appointments.Add(appointment);
                int r = context.SaveChanges();
                if (r > 0)
                {
                    result = true;
                }
            }

            return result;
        }

        public bool AddPayment(Payment p)
        {
            bool result = false;
            if (p != null)
            {
                context.Payments.Add(p);
                int r = context.SaveChanges();
                if (r > 0)
                {
                    result = true;
                }
            }

            return result;
        }
        public bool UpdateAppointmentDate(DateTime d, int appointmentId)
        {
            bool result = false;
            if (d != null && appointmentId != 0)
            {
                Appointment appointment = context.Appointments.Find(appointmentId);
                if (appointment != null)
                {
                    appointment.AppointmentDate = d;
                    int r = context.SaveChanges();
                    if (r > 0)
                    {
                        result = true;
                    }
                }
            }
            return result;
        }
        public List<Appointment> ViewAppointments(string PatId)
        {
            DateTime? TodayDate = (DateTime?)DateTime.Now.Date;
            List<Appointment> list = context.Appointments.Where(m=>m.PatientId==PatId && m.AppointmentDate>=TodayDate).ToList();
           
            return list;
        }
        public bool DeleteAppointment(int appointmentId)
        {
            bool result = false;
            if (appointmentId != 0)
            {
                Appointment appointment = context.Appointments.Find(appointmentId);
                context.Appointments.Remove(appointment);
                int r = context.SaveChanges();
                if (r > 0)
                {
                    result = true;
                }
            }
            return result;
        }

        public bool UpdateAppointment(int appointmentId, Appointment appointment)
        {
            bool result = false;
            if (appointmentId != 0 && appointment != null)
            {
                Appointment a = context.Appointments.Find(appointmentId);
                if (a != null)
                {
                    a.Disease = appointment.Disease;
                    int r = context.SaveChanges();
                    if (r > 0)
                    {
                        result = true;
                    }
                }
            }
            return result;
        }

        public List<Doctor> GetDoctorsByDomian(string category)
        {
            if (category != null)
            {
                List<Doctor> list = context.Doctors.Where(d => d.Specialization == category).ToList();
                if (list != null)
                {
                    return list;
                }
            }
            return new List<Doctor>();
        }

        public bool AddPatient(Patient patient)
        {
            bool result = false;
            if (patient != null)
            {
                context.Patients.Add(patient);
                int r = context.SaveChanges();
                if (r > 0)
                {
                    result = true;
                }
            }

            return result;
        }
        public bool ChangePatientPassword(string PatientId, string newPassword,string oldPassword)
        {
            bool result = false;
            if (PatientId != null)
            {
                Login login = context.Logins.Find(PatientId);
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
                        System.Web.HttpContext.Current.Session.Add("passwordMismatch","Old password doesnt match the password you have entered as old password");
                        return false;
                    }
                }
              
            }
            return result;
        }

        public List<ArrayList> CheckPatientAvailability(DateTime AppointmentDate, string Specialization, out bool doctorAppointmentfound, out bool selectedlistobjectsfound, out bool listofdoctorsfound, out bool doctorbelow5found, out bool enteredsecondforeach)
        {
            doctorAppointmentfound = false;
            selectedlistobjectsfound = false;
            listofdoctorsfound = false;
            doctorbelow5found = false;
            enteredsecondforeach = false;

            System.Web.HttpContext.Current.Session.Add("ConfirmedDate",AppointmentDate);

            List<ArrayList> AvailableDoctors = new List<ArrayList>();

            List<Appointment> DoctorsAppointmentsOnSpecifiedDate = new List<Appointment>();

            foreach (Appointment item in context.Appointments.ToList())
            {
                string specialization = item.Disease.Split(',')[1].ToString().ToLower();
                // if ((specialization == Specialization.ToLower()) && (item.AppointmentDate == (DateTime?)AppointmentDate)) 
                if ((specialization == Specialization.ToLower()) && (item.AppointmentDate == (DateTime?)AppointmentDate))
                {
                    
                    System.Web.HttpContext.Current.Session.Add("ConfirmedDoctor", item.DoctorId);
                    DoctorsAppointmentsOnSpecifiedDate.Add(item);
                }
                else 
                {
                    System.Web.HttpContext.Current.Session.Add("ConfirmedDate",AppointmentDate);
                }
            }
            //--------------------------------------------------------------------------------------------------------
            if (DoctorsAppointmentsOnSpecifiedDate.ToList().Count() > 0)
            {

                var Query = from obj in DoctorsAppointmentsOnSpecifiedDate
                            group obj by obj.DoctorId into grouped
                            select new
                            {
                                DoctorId = grouped.Key
                            };
                List<Doctor> Doctors = context.Doctors.Where(d=>d.Specialization.ToLower()==Specialization.ToLower()).ToList();
                if (Doctors.Count() > 0)
                {
                    listofdoctorsfound = true; //Delete block later
                }
                foreach (Doctor d in Doctors)
                {
                    bool matchfound = false;
                    foreach (var i in Query)
                    {
                        if (d.Id == i.DoctorId)
                        {
                            matchfound = true;
                            break;
                        }

                    }
                    if (matchfound == false)
                    {
                        AvailableDoctors.Add(new ArrayList() { d.Id, 5, "11 AM to 12 PM,12 PM to 1 PM,3 PM to 4 PM,4 PM to 5 PM,5 PM to 6 PM" });
                    }
                }
            }
            //------------------------------------------------------------------------------------------------------------------------------------
            if (DoctorsAppointmentsOnSpecifiedDate.Any())
            {
                doctorAppointmentfound = true; //delete later
                var BusyDoctorsOnDate = from obj in DoctorsAppointmentsOnSpecifiedDate group obj by obj.DoctorId into grouped where grouped.Count() >= 5 select new { DoctorId = grouped.Key, Count = grouped.Count() };
                if (BusyDoctorsOnDate.Count() > 0)
                {
                    selectedlistobjectsfound = true; // delete block later
                }



                // select DoctorID,count(DoctorId) from context.Appointments group by Count(DoctorId),DoctorId having Count(DoctorId)>= 5;

                enteredsecondforeach = true;
                foreach (var appointment in DoctorsAppointmentsOnSpecifiedDate)
                {

                    if (BusyDoctorsOnDate.Count() > 0)
                    {
                        bool IsBusyDoctor = false;
                        foreach (var busyDoctor in BusyDoctorsOnDate)
                        {

                            if (appointment.DoctorId == busyDoctor.DoctorId)
                            {
                                IsBusyDoctor = true;
                                break;
                            }

                        }
                        if (IsBusyDoctor == false)
                        {
                            var DoctorAppointmentCountBelow5 = DoctorsAppointmentsOnSpecifiedDate.ToList().Where(m => m.DoctorId == appointment.DoctorId);

                            int count = DoctorAppointmentCountBelow5.Count();
                            if (count > 0)
                            {
                                doctorbelow5found = true; //delete block later
                            }
                            switch (count)
                            {
                                case 4:
                                    AvailableDoctors.Add(new ArrayList() { appointment.DoctorId, 1, "5 PM to 6 PM" });
                                    break;
                                case 3:
                                    AvailableDoctors.Add(new ArrayList() { appointment.DoctorId, 2, "4 PM to 5 PM,5 PM to 6 PM" });
                                    break;
                                case 2:
                                    AvailableDoctors.Add(new ArrayList() { appointment.DoctorId, 3, "3PM to 4 PM,4 PM to 5 PM,5 PM to 6 PM" });
                                    break;
                                case 1:
                                    AvailableDoctors.Add(new ArrayList() { appointment.DoctorId, 4, "12 PM to 1 PM,3PM to 4 PM,4 PM to 5 PM,5 PM to 6 PM" });
                                    break;
                                default:
                                    break;


                            }
                        }
                    }
                    else
                    {
                        var DoctorAppointmentCountBelow5 = DoctorsAppointmentsOnSpecifiedDate.Where(m => m.DoctorId == appointment.DoctorId).ToList();
                        int count = DoctorAppointmentCountBelow5.Count();
                        if (count > 0)
                        {
                            doctorbelow5found = true; //delete block later
                        }
                        switch (count)
                        {
                            case 4:
                                AvailableDoctors.Add(new ArrayList() { appointment.DoctorId, 1, "5 PM to 6 PM" });
                                break;
                            case 3:
                                AvailableDoctors.Add(new ArrayList() { appointment.DoctorId, 2, "4 PM to 5 PM,5 PM to 6 PM" });
                                break;
                            case 2:
                                AvailableDoctors.Add(new ArrayList() { appointment.DoctorId, 3, "3PM to 4 PM,4 PM to 5 PM,5 PM to 6 PM" });
                                break;
                            case 1:
                                AvailableDoctors.Add(new ArrayList() { appointment.DoctorId, 4, "12 PM to 1 PM,3PM to 4 PM,4 PM to 5 PM,5 PM to 6 PM" });
                                break;
                            default:

                                break;
                        }



                    }


                }


            }
            else
            {
                
                List<Doctor> doctors = context.Doctors.Where(m => m.Specialization.ToLower() == Specialization.ToLower()).ToList();
                foreach (Doctor item in doctors)
                {
                    AvailableDoctors.Add(new ArrayList() { item.Id, 5, "11 AM to 12 PM,12 PM to 1 PM,3 PM to 4 PM,4 PM to 5 PM,5 PM to 6 PM" });
                }
            }
            return AvailableDoctors;
        }

        public Patient ViewDetails(string PatId)
        {
            Patient pat = context.Patients.Find(PatId);
            return pat;
        }


        public bool Edit(string patId,Patient Updated) 
        {
            bool result = false;
            if (patId != null) 
            {
                Patient Existing = context.Patients.Find(patId);
                if (Existing != null) 
                {
                    Existing.Name = Updated.Name;
                    Existing.PatientPhone= Updated.PatientPhone;
                    Existing.PatientGender = Updated.PatientGender;
                    if (context.SaveChanges() > 0) 
                    {
                        result = true;
                    }
                }
            }
            return result;
        }
        public Patient Find(string Id)
        {
            Patient p = context.Patients.Find(Id);
            return p;
        }

        public List<DiagnosisReport> ViewReport(string PatId)
        {
            return context.DiagnosisReports.Where(m => m.PatientId == PatId).ToList();   
        }

        public DiagnosisReport FindReport(int id) 
        {
            return context.DiagnosisReports.Find(id);
        }


        public List<Appointment> GetMissedAppointments(string PatId)
        {
            List<Appointment> list = context.Appointments.Where(m => m.PatientId == PatId && m.AppointmentDate < DateTime.Now && m.Status.ToLower()=="confirmed").ToList();
            return list;
        }

        public List<Payment> GetAllPayments(string currentUser) 
        {
            return context.Payments.Where(m => m.patientId == currentUser).ToList();
        }

        public Payment FindPayment(string TransId) 
        {
            return context.Payments.Find(TransId);
        }

        public List<Doctor> SearchDoctors(string specialization) 
        {
            return context.Doctors.Where(m => m.Specialization == specialization).ToList();
        }
        public bool DeletePatient(string id) 
        {
            bool result = false;
            Patient p = context.Patients.Find(id);
            Login l = context.Logins.Find(id);
            UserImage ui = context.UserImages.Find(id);
            if (p != null & l != null) 
            {
                context.Patients.Remove(p);
                context.Logins.Remove(l);
                context.UserImages.Remove(ui);
                if (context.SaveChanges() > 0) 
                {
                    result = true;

                }
            }
            return result;
        }
    }
}
