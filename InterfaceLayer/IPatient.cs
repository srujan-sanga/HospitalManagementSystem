using HospitalModels.HospitalModels;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InterfaceLayer
{
    public interface IPatient
    {

        bool AddAppointment(Appointment appointment);// implemented and used

        bool AddPayment(Payment payment);

        bool UpdateAppointmentDate(DateTime newAppoitmentDate, int AppointmentId);
        bool DeleteAppointment(int appointmentId);
        bool UpdateAppointment(int appointmentId,Appointment appointment);

        List<Doctor> GetDoctorsByDomian(string Domain);

        bool ChangePatientPassword(string PatientId, string newPassword, string oldPassword);//implemented
        List<ArrayList> CheckPatientAvailability(DateTime AppointmentDate, string Specialization, out bool doctrAppointmentfound, out bool doctorAppointmentfound, out bool selectedlistobjectsfound, out bool listofdoctorsfound, out bool doctorbelow5found);//implemented

        List<Appointment> ViewAppointments(string PatId);//implemented
        bool AddPatient(Patient patient);//implemented
        Patient ViewDetails(string PatId);//mplemented
        bool Edit(string patId,Patient Updated);

        Patient Find(string Id);
        List<DiagnosisReport> ViewReport(string PatId);
        DiagnosisReport FindReport(int id);
        List<Appointment> GetMissedAppointments(string currentUser);
        List<Payment> GetAllPayments(string currentUser);
        Payment FindPayment(string id);
        List<Doctor> SearchDoctors(string v);
        bool DeletePatient(string id);
    }
}
