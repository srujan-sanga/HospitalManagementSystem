using HospitalManagementSystem.Controllers;
using HospitalManagementSystem.Models;
using Microsoft.Ajax.Utilities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace HospitalManagementSystem.Repository
{
    public class DoctorRepository 
    {
        //public HospitalDbContext Context = new HospitalDbContext();
        ////public DoctorRepository(HospitalDbContext db)
        ////{
            
        ////       Context = db;
        ////}
        public DoctorRepository()
        {
            
        }
        public bool Add(Doctor item)
        {
            DoctorController dc = new DoctorController();
            dc.Context.Doctors.Add(item);
            if (dc.Context.SaveChanges()>0)
            {
                return true;
            }
            else 
            {
                return false;
            }

            throw new NotImplementedException();
        }

        public bool Delete(object id)
        {
            DoctorController dc = new DoctorController();

            string Id = (string)id;
            Doctor doctor = dc.Context.Doctors.Where(d => d.Id.Equals(Id)).FirstOrDefault();

            if (doctor != null)
            {
                dc.Context.Doctors.Remove(doctor);
                if (dc.Context.SaveChanges() > 0)
                {
                    return true;
                }
                else
                {
                    return false;
                }
            }
            else 
            {
                return false;
            }
            throw new NotImplementedException();
        }

        public Doctor Find(object id)
        {
            DoctorController dc = new DoctorController();

            string Id = id+"";
            Doctor doctor = dc.Context.Doctors.Where(d => d.Id == Id).FirstOrDefault();
            //Context.Doctors.Find(Id);
            return doctor;
            throw new NotImplementedException();
        }

        public List<Doctor> GetAll()
        {
            DoctorController dc = new DoctorController();

            return dc.Context.Doctors.ToList();
            throw new NotImplementedException();
            
        }

        public List<Patient> Assigned_patients(string id)
        {
            DoctorController dc = new DoctorController();
            
            List<Patient> found_patients = new List<Patient>();
            foreach (Patient p in dc.Context.Patients)
            {
                if (p.ConsultedDoctorId == id)
                {
                    found_patients.Add(p);

                }
                else
                {
                }


            }
            return found_patients;


        }

        public bool Update(object id, Doctor item)
        {
            DoctorController dc = new DoctorController();

            string Id = (string)id;
            Doctor availabledoctor = dc.Context.Doctors.Where(d => d.Id == Id).FirstOrDefault();
            availabledoctor.Name = item.Name;
            availabledoctor.Specialization = item.Specialization;
            if (dc.Context.SaveChanges() > 0)
            {
                return true;
            }
            return false;
            throw new NotImplementedException();
        }








    }
}