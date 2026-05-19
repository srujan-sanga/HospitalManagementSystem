using HospitalBusinessRepositoryLayer;
using HospitalDataLayer;
using HospitalModels.HospitalModels;
using InterfaceLayer;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace HospitalsManagementSystem.Controllers
{

    public class AdminController : Controller
    {
        HospitalDbContext context = new HospitalDbContext();
        //IAdmin iadmin = new AdminRepository();
        private readonly IAdmin iadmin;
        public AdminController(IAdmin iadmin)
        {
            this.iadmin = iadmin;
        }
        // GET: Admin
        public static string DoctorDeleteStatus = null;
        public ActionResult AdminIndex()
        {
            return View();
        }
        public ActionResult AddDoctor()
        {
            return View();
        }
        [HttpPost]
        public ActionResult AddDoctor(FormCollection frmc)
        {
            string DoctorId = "ADOADOC" + (new Random()).Next(001, 999);
            var tempobj = context.Doctors.Find(DoctorId);
            while (tempobj != null)
            {
                DoctorId = "ADOADOC" + (new Random()).Next(001, 999);
                tempobj = context.Doctors.Find(DoctorId);
            }
            string password = "Adoapass@" + (new Random()).Next(001, 999);
            var tempobj1 = context.Logins.Where(m => m.Password == password).FirstOrDefault();
            while (tempobj != null)
            {
                password = "Adoapass@" + (new Random()).Next(001, 999);
                tempobj1 = context.Logins.Where(m => m.Password == password).FirstOrDefault();
            }
            Session.Add("NewPassword", password);
            string name = (string)frmc["doctorName"];
            int age = Convert.ToInt32(frmc["age"]);
            string phoneNumber = (string)frmc["phoneNumber"];
            string gender = (string)frmc["gender"];
            string specialization = (string)frmc["specialization"];
            int hospitalId = Convert.ToInt32(frmc["hospital"]);
            Doctor d = new Doctor()
            {
                Id = DoctorId,
                Name = name,
                DoctorAge = age,
                Doctorphone = phoneNumber,
                DoctorGender = gender,
                Specialization = specialization,
                HospitalId = hospitalId

            };
            Login l = new Login()
            {
                LoginId = DoctorId,
                Password = password,
                Role = "Doctor",
                LoginCount = 0,
                CreatedAt = (DateTime?)DateTime.Now.Date
            };
            bool doctorAdded = iadmin.AddDoctor(d);

            context.Logins.Add(l);
            int r = context.SaveChanges();
            if (r > 0 && doctorAdded)
            {
                UserImage userImage = new UserImage()
                {
                    ImageId = l.LoginId,
                    ImagePath = "default_profileImage.jpg"
                };
                context.UserImages.Add(userImage);
                context.SaveChanges();
                TempData["Message"] = "Doctor Added Successfully";
                return RedirectToAction("AdminIndex");
            }
            TempData["Message"] = "Doctor not added Successfully";
            return View();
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
            bool result = iadmin.ChangeAdminPassword(currentUserId, newPassword, oldPassword);
            if (result)
            {
                TempData["achangePasswordStatus"] = "Password changed successfully";
                return RedirectToAction("AdminIndex", "Admin");

            }
            TempData["achangePasswordStatus"] = "Entered old password Doesnt match old password";
            return RedirectToAction("AdminIndex", "Admin");
        }

        public ActionResult ViewDetails()
        {
            string id = (string)Session["LoginId"];
            Admin d = iadmin.ViewDetails(id);
            if (d != null)
            {
                return View(d);
            }

            return View("Error");
        }

        public ActionResult Edit(string id)
        {
            Admin admin = iadmin.Find(id);
            if (admin != null)
            {
                return View(admin);
            }
            return View("Error");
        }
        [HttpPost]
        public ActionResult Edit(Admin admin)
        {
            string admId = admin.AdminId;
            bool result = iadmin.Edit(admId, admin);
            if (result)
            {

                TempData["AEditStatus"] = "Edited Details Successfully";
                return RedirectToAction("AdminIndex");
            }
            TempData["AEditStatus"] = "OOPS! Can\\'t Edit Details";

            return RedirectToAction("AdminIndex");

        }

        public ActionResult GetAllDoctorsLogs() 
        {
            List<DoctorResignationLog> drl = iadmin.GetAllDoctorLogs();
            return View(drl);
        }
        public ActionResult RemoveDoctor(string id) 
        {
            bool result = iadmin.DeleteDoctor(id);
            if (result) 
            {
                //Session.Add("DoctorDeleted","Doctor Resignation Approved and Deleted Data");
                TempData["DoctorDeleted"] = "Resignation Approved And Deleted Account";
                DoctorDeleteStatus = "Resignation Approved And Deleted Account";
                ViewBag.DoctorDelete = "Resignation Approved And Deleted Account"; 
                return RedirectToAction("GetAllDoctorsLogs");
            }
            //Session.Add("DoctorDeleted", "Cant Approve!! Doctor has Appointments Scheduled");
            TempData["DoctorDeleted"] = "Cant Approve!! Doctor has Appointments Scheduled";
            DoctorDeleteStatus = "Cant Approve!! Doctor has Appointments Scheduled";
            ViewBag.DoctorDelete = "Resignation Approved And Deleted Account";

            return RedirectToAction("GetAllDoctorsLogs");

        }

        public ActionResult FindDoctor()
        {
            return View();
        }
        [HttpPost]
        public ActionResult FindDoctor(FormCollection frmc)
        {

            string item = (string)frmc["search"];
           
            List<Doctor> list = iadmin.FindDoctor(item);
            return View(list);
        }

        public ActionResult ViewImage() 
        {
            
            return View();
        }

        public ActionResult SeePayments() 
        {
            List<Payment> list = iadmin.SeeAllPayments();
            double count = list.Sum(m=>m.NetAmount);
            Session.Add("SumOfMoney", count);
            return View(list);  
        }
        public ActionResult SeePatients() 
        {
            List<Patient> list = iadmin.SeeAllPatients();
            return View(list);
        }
        public ActionResult SeeDoctors() 
        {
            List<Doctor> list = iadmin.SeeAllDoctors();
            return View(list);
        }

        public ActionResult GetHospitalId() 
        {
            return View();
        }
        [HttpPost]
        public ActionResult PaientsByHospital(FormCollection frmc) 
        {
            int id = Convert.ToInt32(frmc["Hospital"]);
            List<Patient> list = iadmin.FindPatientsByHospital(id);
            return View(list);
        }
        public ActionResult GetHospitalId1()
        {
            return View();
        }
        [HttpPost]
        public ActionResult DoctorsByHospital(FormCollection frmc)
        {
            int id = Convert.ToInt32(frmc["Hospital"]);
            List<Doctor> list = iadmin.FindDoctorsByHospital(id);
            return View(list);
        }
    }
}