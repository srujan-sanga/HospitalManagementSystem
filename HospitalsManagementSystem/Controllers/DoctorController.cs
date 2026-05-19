using HospitalBusinessRepositoryLayer;
using HospitalModels.HospitalModels;
using InterfaceLayer;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Reflection.Metadata.Ecma335;
using System.Web;
using System.Web.Mvc;
using System.Web.UI.WebControls;


namespace HospitalsManagementSystem.Controllers
{
    public class DoctorController : Controller
    {
        // GET: Doctor

        private readonly IDoctor idoctor;
        public DoctorController(IDoctor idoctor)
        {
            this.idoctor = idoctor;
        }

        public ActionResult DoctorIndex()
        {
            return View();
        }
        public ActionResult ShowAppointments() 
        {
            if (TempData["IsPost"] != null && (bool)TempData["IsPost"] ) 
            {
                DateTime? SelectedDate = (DateTime?)Session["selectedDate"];
                string currentId = (string)Session["LoginId"];
                List<Appointment> appointments = idoctor.ShowAppointments(currentId, SelectedDate);
                return View(appointments);
            }
           
            return View();
        }
        [HttpPost]
        public ActionResult showAppointments(FormCollection frmc) 
        {
            DateTime date = Convert.ToDateTime(frmc["Date"]);
            DateTime? SelectedDate = (DateTime?)date;
            Session.Add("selectedDate",SelectedDate);
            string currentId = (string)Session["LoginId"];
            List<Appointment> appointments = idoctor.ShowAppointments(currentId,SelectedDate);
            
            return View(appointments);

        }

        public ActionResult DeleteAppointment(int id) 
        {
            TempData["IsPost"] = true;
            
            bool result = idoctor.DeleteAppointment(id);
            
            return RedirectToAction("showAppointments");
            
        }

        public ActionResult EditAppointment(int id) 
        {
            TempData["IsPost"] = true;

            bool result = idoctor.UpdateAppointmentStatus("checked",id);

            return RedirectToAction("showAppointments");
        }

        public ActionResult ChangePassword()
        {
            return View();
        }
        [HttpPost]
        public ActionResult ChangePassword(FormCollection frmc)
        {
            string currentUserId = (string)Session["LoginId"];
            string newPassword = (string)frmc["newPassword"];
            string oldPassword = (string)frmc["oldPassword"];
            bool result = idoctor.ChangeDoctorPassword(currentUserId, newPassword, oldPassword);
            if (result)
            {
                TempData["dchangePasswordStatus"] = "Password changed successfully";
                return RedirectToAction("DoctorIndex");

            }
            TempData["dchangePasswordStatus"] = "Entered old password Doesnt match old password";
            return RedirectToAction("DoctorIndex");
        }

        public ActionResult ViewDetails() 
        {
            string id = (string)Session["LoginId"];
            Doctor d = idoctor.ViewDetails(id);
            if (d != null) 
            {
                return View(d);
            }
            
            return View("Error");
        }
         public ActionResult ViewConsultedPatients()
         {
            string currentDocId = (string)Session["LoginId"];
            List<Appointment> list = idoctor.ViewConsultedPatients(currentDocId);
            return View(list);
         }

        public ActionResult GenerateReport(int id,string patId)
        {
            
            Session.Add("AppointmentId", id);
            Session.Add("PatientId", patId);
            DiagnosisReport dr = new DiagnosisReport();
            return View(dr);
        }
        [HttpPost]
        public ActionResult GenerateReport(DiagnosisReport dr)
        {
            if (dr != null) 
            {
                string currentDoctor = (string)Session["LoginId"];
                dr.ApppointmentId = Convert.ToInt32(Session["AppointmentId"]);
                dr.PatientId = (string)Session["PatientId"];
                dr.Date = DateTime.Now;
                dr.DoctorId = currentDoctor;
                dr.status = "Generated";
                bool result = idoctor.GeneratePatientDiagnosisReport(dr);
                if (result) 
                {
                    return RedirectToAction("ViewConsultedPatients");
                }
                return Content("Doctor Null");
            }
            return View("Error");
            
        }

        public ActionResult Edit(string id)
        {
            Doctor doctor = idoctor.Find(id);
            if (doctor != null)
            {
                return View(doctor);
            }
            return View("Error");
        }
        [HttpPost]
        public ActionResult Edit(Doctor doctor)
        {
            string DocId = doctor.Id;
            bool result = idoctor.Edit(DocId, doctor);
            if (result)
            {

                TempData["DEditStatus"] = "Edited Details Successfully";
                return RedirectToAction("DoctorIndex");
            }
            TempData["DEditStatus"] = "OOPS! Can\\'t Edit Details";

            return RedirectToAction("DoctorIndex");

        }

        public ActionResult Resign() 
        {
           
            return View();
        }

        [HttpPost]
        public ActionResult Resign(FormCollection frmc)  
        {
            string reason  =  (string)frmc["reason"];
            string currentId = (string)Session["LoginId"];
            bool result = idoctor.Resign(currentId, reason);
            if (result) 
            {
                TempData["ResignStatus"] = "Applied";
                return RedirectToAction("DoctorIndex");
            }
            TempData["ResignStatus"] = "Not Applied";
            return RedirectToAction("DoctorIndex");

        }

        public ActionResult CancelResignation() 
        {
            string currentId = (string)Session["LoginId"];

            bool result = idoctor.CancelResignation(currentId);
            if (result) 
            {
                TempData["ResignStatus"]="Resignation Cancelled";
                return RedirectToAction("DoctorIndex");
            }
            TempData["ResignStatus"] = "Cant Delete!!";

            return RedirectToAction("DoctorIndex");
        }
        public ActionResult AllAppoinments() 
        {
            string DocId = (string)Session["LoginId"];
            List<Appointment> list = idoctor.GetAllAppointments(DocId);
            return View(list);
        }

        public ActionResult ViewImage() 
        {
            return View();
        }
    }
}