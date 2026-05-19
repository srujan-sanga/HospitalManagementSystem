
using HospitalManagementSystem.Models;
using HospitalManagementSystem.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Policy;
using System.Web;
using System.Web.Mvc;

namespace HospitalManagementSystem.Controllers
{
    public class PatientController : Controller
    {
        
        //public PatientController(HospitalDbContext db)
        //{
        //    this.db = db;
        //}
        public PatientRepository repository = new PatientRepository();
        // GET: Patient
        public PatientController()
        {
            
        }
        public ActionResult Index()
        {
            List<Patient> patients = repository.GetAll();
            return View(patients);
        }

        // GET: Patient/Details/5
        public ActionResult Details(string id)
        {
            Patient patient = repository.Find(id);
            return View(patient);
        }

        // GET: Patient/Create
        public ActionResult Create()
        {
            Patient p = new Patient();
            return View(p);
        }

        // POST: Patient/Create
        [HttpPost]
        public ActionResult Create(Patient p)
        {


            if (ModelState.IsValid)
            {

                p.DiseaseSymptoms = p.PatientDescription.Split(',')[0];
                p.RecommendedSpecialization = p.PatientDescription.Split(',')[1];

                //string doctorId = repository.Add(p, out bool copyinserted, out bool statusupdated, out bool doctorfound);
                if (repository.Add(p,out bool statusupdated, out bool doctorfound) && statusupdated && doctorfound)
                {
                    return RedirectToAction("Index");
                }

                
                else if (!statusupdated) { return Content("Status not updated in status table"); }

                else if (!doctorfound) { return Content("No spezialized doctor for that symptom"); }
                else { return Content("Not even trying to add"); }
            }
            // TODO: Add insert logic here
            return Content("Model State is not valid ");

            //return Content(doctorId);
            
            
        }

        // GET: Patient/Edit/5
        public ActionResult Edit(int id)
        {
            
            //ViewData["DoctorIds"] = new SelectList(DoctorsList, "Id", "Id");
            Patient p = repository.Find(id);
            return View(p);
        }

        // POST: Patient/Edit/5
        [HttpPost]
        public ActionResult Edit(Patient p)
        {
            //try
            //{
                // TODO: Add update logic here
                if (ModelState.IsValid)
                {
                    p.DiseaseSymptoms = p.PatientDescription.Split(',')[0];
                    p.RecommendedSpecialization = p.PatientDescription.Split(',')[1];
                    string tempId = p.Id;
                    bool result = repository.Update(tempId, p);
                    if (result)
                    {
                        return RedirectToAction("Index");
                    }
                    else { return View(); }
                }
                else {//8697578034
               
                return View(); }
                    
                    
               
                
            //}
            //catch
            //{
            //    return View();
            //}
        }

        // GET: Patient/Delete/5
        public ActionResult Delete(string id)
        {
            Patient p = repository.Find(id);
            return View(p);
        }

        // POST: Patient/Delete/5
        [HttpPost]
        public ActionResult Delete(Patient p)
        {
            try
            {
                // TODO: Add delete logic here
                
                    string tempId = p.Id;
                    bool result = repository.Delete(tempId);
                    if (result) 
                    {
                        return RedirectToAction("Index"); 
                    }


                return View(p);
            }
            catch
            {
                return View(p);
            }
        }

        // Diaplaying Patients_Status

        public ActionResult Patient_Status() 
        {
            return View();
        }

    }
}
