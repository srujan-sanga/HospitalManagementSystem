using HospitalManagementSystem.Models;
using HospitalManagementSystem.Repository;
using Microsoft.Ajax.Utilities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Remoting.Contexts;
using System.Security.Policy;
using System.Web;
using System.Web.Mvc;

namespace HospitalManagementSystem.Controllers
{
    public class DoctorController : Controller
    {
        public HospitalDbContext Context = new HospitalDbContext();
        
        public DoctorRepository repository = new DoctorRepository();
        
        // GET: Doctor
        public DoctorController()
        {
            
        }
        public ActionResult Index()
        {
            List<Doctor> list = repository.GetAll();
            return View(list);
        }

        // GET: Doctor/Details/5
        public ActionResult Details(string id)
        {
            Doctor d = repository.Find(id);
            return View(d);
        }
        [HttpPost]
        public ActionResult Details(Doctor doctor)
        {
            //Doctor d = context.Doctors.Find(id);
            return View(doctor);
        }


        // GET: Doctor/Create
        public ActionResult Create()
        {
            Doctor d = new Doctor();
            return View(d);
        }
        [HttpPost]
        public ActionResult Create(Doctor m)
        {
            // Doctor d = new Doctor();
            try

            {
                if (ModelState.IsValid)
                {
                    bool duplicateId = false;
                    Doctor d = repository.Find(m.Id);
                    if (d != null) 
                    {
                        duplicateId = true;
                    }
                    if (!duplicateId) 
                    {
                        bool b = repository.Add(m);
                        if (b)
                        { 
                            return RedirectToAction("Index");
                        }
                        else { return View("Error"); }
                    }
                    return Content($"Doctor Id Must be Unique \n Id {m.Id} was already allotted to {d.Name} ");
                }
                else
                {
                    return View(m);
                }
            }
            catch 
            {
                return View();
            }
            }

        // POST: Doctor/Create
        //[HttpPost]
        //public ActionResult Create(FormCollection collection)
        //{
        //    try
        //    {
        //        // TODO: Add insert logic here

        //        return RedirectToAction("Index");
        //    }
        //    catch
        //    {
        //        return View();
        //    }
        //}

        // GET: Doctor/Edit/5

        public ActionResult AssignedPatients(string id) 
        {
            ViewBag.DoctorId = id;
            ViewBag.DoctorName = repository.Find(id).Name;
             List<Patient> list = repository.Assigned_patients(id);

            if (list!=null) 
            {
                return View(list);
            }
            return Content("This Doctor Have No Assigned Patients");
        }
        public ActionResult Edit(string id)
        {
            Doctor doctor = repository.Find(id);
            return View(doctor);
        }

        // POST: Doctor/Edit/5
        [HttpPost]
        public ActionResult Edit(Doctor doctor)
        {
            try
            {
                string id = doctor.Id;
                bool b =  repository.Update(id,doctor);
                if (b) { return RedirectToAction("Index"); }
                else { return View(); }
                
            }
            catch
            {
                return View();
            }
        }

        // GET: Doctor/Delete/5
        public ActionResult Delete(string id)
        {
            Doctor doctor = repository.Find(id);
            return View(doctor);
        }

        // POST: Doctor/Delete/5
        [HttpPost]
        public ActionResult Delete(Doctor doctor)
        {
            try
            {
                string id = doctor.Id;
                bool result = repository.Delete(id);
                if (result) { return RedirectToAction("Index"); }
                else 
                {
                    return View();
                }
            }
            catch
            {
                return View();
            }
        }
    }
}
