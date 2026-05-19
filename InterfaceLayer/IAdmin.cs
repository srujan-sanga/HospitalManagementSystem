using HospitalModels.HospitalModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InterfaceLayer
{
    public interface IAdmin
    {
        List<Doctor> GetAllDoctors();
         List<Doctor> FindDoctor(string Id);
         bool AddDoctor(Doctor obj);
         bool UpdateDoctor(Doctor obj);
         bool DeleteDoctor(string id);

        List<Doctor> GetDoctorsByHospital(int id);
        bool ChangeAdminPassword(string currentUserId, string newPassword, string oldPassword);
        Admin ViewDetails(string id);
        bool Edit(string AdminId, Admin Updated);
        Admin Find(string id);
        List<DoctorResignationLog> GetAllDoctorLogs();
        List<Payment> SeeAllPayments();
        List<Patient> SeeAllPatients();
        List<Doctor> SeeAllDoctors();
        List<Patient> FindPatientsByHospital(int id);
        List<Doctor> FindDoctorsByHospital(int id);
    }
}
