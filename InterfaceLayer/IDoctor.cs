using HospitalModels.HospitalModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InterfaceLayer
{
    public interface IDoctor
    {
        List<Patient> GetAllPatients(string DoctorId);
        
        List<Appointment> ShowAppointments(string DoctorId,DateTime? d);
        bool DeleteAppointment(int id);

       
        bool UpdateAppointmentStatus(string status, int AppointmentId);
        
        bool GeneratePatientDiagnosisReport(DiagnosisReport diagnosisReport);

        bool UpdatePatientDiagnosisReport(DiagnosisReport diagnosisReport);
        bool CheckPayment(string PatientId);

        bool ChangeDoctorPassword(string PatientId, string newPassword, string oldPassword);
        Doctor ViewDetails(string DocId);
        List<Appointment> ViewConsultedPatients(string DocId);
        bool Edit(string docId, Doctor doctor);
        Doctor Find(string id);
        bool Resign(string currentId,string Reason);
        bool CancelResignation(string currentId);
        List<Appointment> GetAllAppointments(string docId);
    }
}
