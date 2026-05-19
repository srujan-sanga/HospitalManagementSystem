
using HospitalManagementSystem.Controllers;
using HospitalManagementSystem.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Web;
using System.Web.WebSockets;

namespace HospitalManagementSystem.Repository
{
    public class PatientRepository 
    {
        //public HospitalDbContext Context = new HospitalDbContext();
        //public PatientRepository(HospitalDbContext db)
        //{
        //    this.Context = db;
        //}
        public PatientRepository()
        {
            
        }
        public DoctorRepository dr = new DoctorRepository();    


        //public bool Add(Patient item)
        //{
        //    Context.Patients.Add(item);
        //    if (Context.SaveChanges() > 0)
        //    {
        //        return true;
        //    }
        //    else
        //    {
        //        return false;
        //    }
        //    throw new NotImplementedException();
        //}

        public bool Delete(object id)
        {
            DoctorController dc = new DoctorController();

            string Id = (string)id;
            Patient patient = dc.Context.Patients.Where(p => p.Id.Equals(Id)).FirstOrDefault();
            if (patient == null) 
            {
                return false;
            }
            if (patient != null)
            {
                dc.Context.Patients.Remove(patient);
                if (dc.Context.SaveChanges() > 0)
                {
                    PatientStatus p = dc.Context.PatientsStatus.Where(ps => ps.PatientId.Equals(Id)).FirstOrDefault();
                    p.Status = "Discharged";
                    dc.Context.SaveChanges();
                    return true;
                }
                else
                {
                    return false;
                }
            }
            else
            {
                //Console.WriteLine("Doctor not found");
            }
            throw new NotImplementedException();
        }

        public Patient Find(object id)
        {
            string Id = (string)id;

            DoctorController dc = new DoctorController();

            Patient patient =  dc.Context.Patients.Where(p => p.Id.Equals(Id)).FirstOrDefault();
            return patient;
            throw new NotImplementedException();
        }

        public List<Patient> GetAll()
        {
            DoctorController dc = new DoctorController();

            return dc.Context.Patients.ToList();
            throw new NotImplementedException();
        }

        public bool Update(object id, Patient item)
        {
            DoctorController dc = new DoctorController();

            string Id = (string)id;
            Patient availablepatient = dc.Context.Patients.Where(p => p.Id.Equals(Id)).FirstOrDefault();
            if (availablepatient == null)
            {
                return false;
            }
            availablepatient.Name = item.Name;
            availablepatient.ConsultedDoctorId = item.ConsultedDoctorId;
            availablepatient.Appointment = item.Appointment;
            availablepatient.DiseaseSymptoms = item.DiseaseSymptoms;
            if (dc.Context.SaveChanges() > 0)
            {
                return true;
            }
            return false;
            throw new NotImplementedException();
        }



        public bool Add(Patient patient,out bool statusupdated,out bool doctorfound)
        {
            DoctorController dc = new DoctorController();
            bool flag = false ;
           
            
            statusupdated = false;
            doctorfound = true;
            string doctorid = "";/*db.Doctors.Where(d=>d.DoctorDomain.ToLower().Equals(pdesc.ToLower())).FirstOrDefault().DoctorId;*/
            
                foreach (Doctor d in dc.Context.Doctors)
                {
                

                    if (d.Specialization.ToLower() == patient.RecommendedSpecialization.ToLower())
                    {
                        
                        doctorid = d.Id;
                    }
                }

            // return doctorid;

            if (doctorid != null)
            {

                patient.ConsultedDoctorId = doctorid;

                dc.Context.Patients.Add(patient);
                if (dc.Context.SaveChanges() > 0)
                {
                    flag = true;



                    PatientStatus ps = new PatientStatus()
                    {
                        Status = "Admitted",
                        PatientId = patient.Id
                    };
                    dc.Context.PatientsStatus.Add(ps);
                    if (dc.Context.SaveChanges() > 0)
                    {
                        statusupdated = true;

                    }
                    else
                    {
                        statusupdated = false;
                    }

                }
                else
                {
                    flag = false;
                }

            }
            else
            {
                doctorfound = false;
            }

            return flag;
            throw new NotImplementedException();
        }

        public List<PatientStatus> GetPatientStatus() 
        {
            
            
            DoctorController dc = new DoctorController();
            List<PatientStatus> list1 = dc.Context.PatientsStatus.ToList();

            return list1;
        }

    }
}