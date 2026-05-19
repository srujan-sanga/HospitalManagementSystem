


using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http.Headers;
using System.Web;
using System.Web.Mvc;
using HospitalModels.HospitalModels;
using HospitalDataLayer;
using System.Web.UI.WebControls;
using System.Data.Entity;
using System.IO;
using System.Text;

namespace HospitalsManagementSystem.Controllers
{
    public class HomeController : Controller
    {
        HospitalDbContext context = new HospitalDbContext();
        public ActionResult Index()
        {
            return View();
        }


        public ActionResult About()
        {
            ViewBag.Message = "Your application description page.";

            return View();
        }

        public ActionResult Contact()
        {
            ViewBag.Message = "Your contact page.";

            return View();
        }
        public ActionResult Login() 
        {
            return View();
        }
        [HttpPost]
        public ActionResult Login(FormCollection frmc)
        {
            
            string loginId = frmc["LoginId"];
            
            string password = frmc["Password"];
            
            string role = frmc["Role"];
            HospitalModels.HospitalModels.Login login = null;

            if (role != "Doctor")
            {
                string Password = Convert.ToBase64String(Encoding.UTF8.GetBytes(password));
                login = context.Logins.Where(l => l.LoginId == loginId && l.Password == Password && l.Role.ToLower() == role.ToLower()).FirstOrDefault();

            }
            else 
            {
                login = context.Logins.Where(l => l.LoginId == loginId && l.Password == password && l.Role.ToLower() == role.ToLower()).FirstOrDefault();

            }
            HospitalModels.HospitalModels.Login login1 = context.Logins.Where(l => l.LoginId == loginId && l.Role == role).FirstOrDefault();

            if (login != null)
            {
                Session.Add("LoginId", login.LoginId);
                if (login.Role.ToLower() == "admin")
                {
                    HospitalDbContext db = new HospitalDbContext();
                    string AdminId = (string)Session["LoginId"];
                    db.Logins.Find(AdminId).LoginCount += 1;
                    db.SaveChanges();
                    return RedirectToAction("AdminIndex","Admin");
                    //return RedirectToAction("AdminHome");
                }
                if (login.Role.ToLower() == "patient")
                {
                    HospitalDbContext db = new HospitalDbContext();
                    string patId = (string)Session["LoginId"];
                    db.Logins.Find(patId).LoginCount += 1;
                    db.SaveChanges();
                    return RedirectToAction("PatientIndex", "Patient");
                    //return RedirectToAction("CustomerHome");
                }
                if (login.Role.ToLower() == "doctor") 
                {
                    HospitalDbContext db = new HospitalDbContext();
                    string DoctorId = (string)Session["LoginId"];
                    db.Logins.Find(DoctorId).LoginCount += 1;
                    db.SaveChanges();
                    return RedirectToAction("DoctorIndex","Doctor");
                }
            }
            
            else if (login1 != null) 
            {
                ViewBag.ErrorMessage = "Invalid Username Or Password";
                return View();
            }
            else
            {
                ViewBag.ErrorMessage = "User Not Found";

                return View();
            }
            return View();
        }

        public ActionResult Register()
        {
            Patient patient = new Patient();
            patient.Id = "ADOAPAT" + (new Random()).Next(0001, 99999);
            var tempobj = context.Patients.Find(patient.Id);
            while (tempobj != null) 
            {
               patient.Id = "ADOAPAT" + (new Random()).Next(0001, 99999);
               tempobj = context.Patients.Find(patient.Id);
            }
            Session.Add("PatientId", patient.Id);
            return View(patient);
        }

        [HttpPost]
        public ActionResult Register(Patient patient)
        {
            try
            {
                context.Patients.Add(patient);
                int r = context.SaveChanges();
            
                if (r > 0)
                {
               
                
                    return RedirectToAction("CreatePassword");
                    
                }
            }
            catch (Exception ex)
            {
                ViewBag.Message = "Inserting in to Patients Failed";
                return View("Error");
            }

            return View();
        }

        //------------------------------------------------------------------------

        public ActionResult CreatePassword() 
        {
            HospitalModels.HospitalModels.Login login = new HospitalModels.HospitalModels.Login();
            login.LoginId = (string)Session["PatientId"];
            login.Role = "Patient";

            return View(login);
        }
        [HttpPost]
        public ActionResult CreatePassword(HospitalModels.HospitalModels.Login l) 
        {
            /*l.LoginId = (string)Session["PatientId"];
            l.Role = "Patient";
            return Content(l.Password + " " + l.LoginId+" "+l.Role);*/
            try
            {

                //return Content(l.Password + " " + l.LoginId + " " + l.Role);
                if (ModelState.IsValid)
                {
                    string tempPassword = l.Password;
                    var bytes = Encoding.UTF8.GetBytes(tempPassword);
                    string encodedPassword = Convert.ToBase64String(bytes);
                    l.Password = encodedPassword;
                    l.LoginCount = 0;
                    
                    context.Logins.Add(l);

                    if (context.SaveChanges() > 0)
                    {
                        UserImage userImage = new UserImage()
                        {
                            ImageId = l.LoginId,
                            ImagePath = "default_profileImage.jpg"
                        };
                        context.UserImages.Add(userImage);
                        context.SaveChanges();
                        ViewBag.LoginStatus = "Registration Success\nNow Login from Login page with Registered credentials.s";
                        return View("Success");
                    }
                }
                else
                {
                    return View(l);
                }

            }
            catch (Exception)
            {
                return View("Error");
            }
            return Content("Error");

        }

        public ActionResult UploadImage() 
        {
            return View();
        }


        [HttpPost]
        public ActionResult UploadImage(HttpPostedFileBase file)
        {
            try
            {
                if (file != null && file.ContentLength > 0)
                {
                    var fileName = Path.GetFileName(file.FileName);
                    var path = Path.Combine(Server.MapPath("~/Content/Images/"), fileName);
                    file.SaveAs(path);
                    string Id = (string)Session["LoginId"];
                    HospitalDbContext db = new HospitalDbContext();
                    var user = db.UserImages.Find(Id);
                    user.ImagePath = fileName;
                    db.Entry(user).State = EntityState.Modified;
                    db.SaveChanges();
                }
                Session["LastAction"] = ControllerContext.RouteData.Values["action"].ToString();
                Session["LastController"] = ControllerContext.RouteData.Values["controller"].ToString();
                string lastaction = (string)Session["LastAction"];
                string lastcontroller = (string)Session["LastController"];
                return RedirectToAction(lastaction, lastcontroller);
               //return Content(lastaction + " " + lastcontroller);
               
            }
            catch (Exception ex)
            {
                // Log the exception message
                System.Diagnostics.Debug.WriteLine(ex.Message);
                // You can also show a friendly error message to the user
                ViewBag.UploadError = "An error occurred while uploading the image. Please try again.";
                return View();
            }
        }

        public ActionResult UploadDocImage() 
        {
            return View();
        }

        [HttpPost]
        public ActionResult UploadDocImage(HttpPostedFileBase file)
        {
            try
            {
                if (file != null && file.ContentLength > 0)
                {
                    var fileName = Path.GetFileName(file.FileName);
                    var path = Path.Combine(Server.MapPath("~/Content/Images/"), fileName);
                    file.SaveAs(path);
                    string Id = (string)Session["LoginId"];
                    HospitalDbContext db = new HospitalDbContext();
                    var user = db.UserImages.Find(Id);
                    user.ImagePath = fileName;
                    db.Entry(user).State = EntityState.Modified;
                    db.SaveChanges();
                }
                //Session["LastAction"] = ControllerContext.RouteData.Values["action"].ToString();
                //Session["LastController"] = ControllerContext.RouteData.Values["controller"].ToString();
                string lastaction = (string)Session["CurrentAction"];
                string lastcontroller = (string)Session["CurrentController"];
                return RedirectToAction("DoctorIndex", "Doctor");
                //return Content(lastaction + " " + lastcontroller);
                //return RedirectToAction(lastaction, lastcontroller);
            }
            catch (Exception ex)
            {
                // Log the exception message
                System.Diagnostics.Debug.WriteLine(ex.Message);
                // You can also show a friendly error message to the user
                ViewBag.UploadError = "An error occurred while uploading the image. Please try again.";
                return View();
            }
        }



        public ActionResult UploadAdminImage()
        {
            return View();
        }

        [HttpPost]
        public ActionResult UploadAdminImage(HttpPostedFileBase file)
        {
            try
            {
                if (file != null && file.ContentLength > 0)
                {
                    var fileName = Path.GetFileName(file.FileName);
                    var path = Path.Combine(Server.MapPath("~/Content/Images/"), fileName);
                    file.SaveAs(path);
                    string Id = (string)Session["LoginId"];
                    HospitalDbContext db = new HospitalDbContext();
                    var user = db.UserImages.Find(Id);
                    user.ImagePath = fileName;
                    db.Entry(user).State = EntityState.Modified;
                    db.SaveChanges();
                }
                Session["LastAction"] = ControllerContext.RouteData.Values["action"].ToString();
                Session["LastController"] = ControllerContext.RouteData.Values["controller"].ToString();
                string lastaction = (string)Session["LastAction"];
                string lastcontroller = (string)Session["LastController"];
                //return RedirectToAction("AdminIndex", "Admin");
                //return Content(lastaction + " " + lastcontroller);
                return RedirectToAction(lastaction, lastcontroller);
            }
            catch (Exception ex)
            {
                // Log the exception message
                System.Diagnostics.Debug.WriteLine(ex.Message);
                // You can also show a friendly error message to the user
                ViewBag.UploadError = "An error occurred while uploading the image. Please try again.";
                return View();
            }
        }



    }
}





