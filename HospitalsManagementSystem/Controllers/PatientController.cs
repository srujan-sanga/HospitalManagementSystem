using HospitalBusinessRepositoryLayer;
using HospitalDataLayer;
using HospitalModels.HospitalModels;
using InterfaceLayer;
using iTextSharp.text;
using iTextSharp.text.pdf;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Data.Entity;
using System.IO;
using System.Linq;
using System.Reflection.Metadata;
using System.Web;
using System.Web.Mvc;
using System.Xml.Linq;

namespace HospitalsManagementSystem.Controllers
{
    public class PatientController : Controller
    {
        // GET: Patient
        private readonly IPatient ipatient;
        public PatientController(IPatient ipatient)
        {
            this.ipatient = ipatient;
        }



        public ActionResult PatientIndex()
        {


            return View();
        }

        public ActionResult BookAppointment()
        {
            Appointment appointment = new Appointment();
            return View(appointment);
        }
        [HttpPost]
        public ActionResult BookAppointment(Appointment appointment)
        {
            DateTime date = (DateTime)appointment.AppointmentDate;


            Session.Add("DateToCheck", date);
            Session.Add("Disease", appointment.Disease);
            Session.Add("Specialization", appointment.Disease.Split(',')[1]);
            return RedirectToAction("CheckAvailability");
        }
        public ActionResult CheckAvailability()
        {

            DateTime DateToCheck = DateTime.Now;
            string Specialization = null;
            if (Session["DateToCheck"] is DateTime)
            {
                DateToCheck = (DateTime)Session["DateToCheck"];
            }
            if (Session["Specialization"] is string)
            {
                Specialization = (string)Session["Specialization"];
            }
            if (DateToCheck != null && DateToCheck >= DateTime.Now.Date && Specialization != null)
            {
                List<ArrayList> list = ipatient.CheckPatientAvailability(DateToCheck, Specialization, out bool stage1, out bool stage2, out bool stage3, out bool stage4, out bool stage5);


                if (list != null)
                {
                    HashSet<string> seenDoctorIds = new HashSet<string>();
                    List<System.Collections.ArrayList> newList = new List<System.Collections.ArrayList>();

                    foreach (System.Collections.ArrayList item in list)
                    {
                        string doctorId = item[0].ToString().ToLower();
                        if (!seenDoctorIds.Contains(doctorId))
                        {
                            seenDoctorIds.Add(doctorId);
                            newList.Add(item);
                        }
                    }

                    return View(newList);



                }






                return Content("List Returned is null");
            }
            return Content("Date Must be greater than today");
        }

        //---------------------------------------------------------------------------------------


        public ActionResult ConsultAndBook(string DoctorId, DateTime? selectedDate)
        {
            Session.Add("DoctorIdToAddAppointment", DoctorId);
            List<string> AllSlots = new List<string>() { "10 AM to 11 AM", "11 AM to 12 PM", "02 PM to 03 PM", " 03 PM to 04 PM ", "04 PM to 05 PM " };
            HospitalDbContext context = new HospitalDbContext();

            List<Appointment> BookedSlots = context.Appointments.Where(m => m.DoctorId == DoctorId && m.AppointmentDate == selectedDate).ToList();
            Session.Add("CurrentDoctorName", context.Doctors.Find(DoctorId).Name);
            List<string> AvailableSlots = new List<string>();
            foreach (string i in AllSlots)
            {
                bool foundInBooked = false;
                foreach (var j in BookedSlots)
                {
                    if (i == j.TimeSlot)
                    {
                        foundInBooked = true;
                        break;
                    }
                }
                if (foundInBooked == false)
                {
                    AvailableSlots.Add(i);
                }
            }
            return View(AvailableSlots);
        }


        public ActionResult Payment(int AppointmentId)
        {
            Session.Add("AppointmentId", AppointmentId);
            return View();
        }

        [HttpPost]
        public ActionResult Payment(FormCollection frmc)
        {
            HospitalDbContext context = new HospitalDbContext();
            string transactionId = "TRANSACTIONID" + new Random().Next(000001, 999999);
            Payment p = context.Payments.Find(transactionId);

            while (p != null)
            {
                transactionId = "TRANSACTIONID" + new Random().Next(000001, 999999);
                p = context.Payments.Find(transactionId);
            }
            Payment payment = new Payment() {
                TransactionId = transactionId,
                TransactionDate = DateTime.Now.Date,
                patientId = (string)Session["LoginId"],
                AppointmentId = (int)Session["AppointmentId"],
                NetAmount = 500,
                Status = "Paid"
            };
            bool r = ipatient.AddPayment(payment);
            DateTime ConfirmedDate = (DateTime)Session["ConfirmedDate"];
            string slotTime = (string)Session["Slot"];

            if (r)
            {
                ViewBag.SuccessMessage = "Your Booking for Date " + ConfirmedDate + " at " + slotTime + " with Dr." + (string)Session["CurrentDoctorName"] + " Was Successful";
                return View("BookingSuccess");
            }
            return View();
        }



        [HttpPost]
        public ActionResult AddAppointment(FormCollection frmc)  //  Recieves Data from Consult and Book View And 
        {


            string slotTime = frmc["slot"];
            Session.Add("Slot", slotTime);
            string doctorId = (string)Session["DoctorIdToAddAppointment"];
            DateTime? ConfirmedDate = (DateTime?)Session["ConfirmedDate"];
            string patientId = (string)Session["LoginId"];
            string disease = (string)Session["Disease"];
            Appointment appointment = new Appointment()
            {
                /*AppointmentId = 0,*/
                AppointmentDate = ConfirmedDate,
                PatientId = patientId,
                Disease = disease,
                DoctorId = doctorId,
                Status = "Confirmed",
                TimeSlot = slotTime
            };

            bool result = ipatient.AddAppointment(appointment);
            if (result)
            {
                HospitalDbContext context = new HospitalDbContext();
                int appointmentId = context.Appointments.Max(m => m.AppointmentId);
                return RedirectToAction("Payment", new { AppointmentId = appointmentId });
                ViewBag.SuccessMessage = "Your Booking for Date " + ConfirmedDate + " at " + slotTime + " with Dr." + (string)Session["CurrentDoctorName"] + " Was Successful";
                return View("BookingSuccess");
            }

            return View("Error");
        }


        public ActionResult ViewAppointments()
        {
            string patId = (string)Session["LoginId"];
            List<Appointment> list = ipatient.ViewAppointments(patId);

            return View(list);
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
            bool result = ipatient.ChangePatientPassword(currentUserId, newPassword, oldPassword);
            if (result)
            {
                TempData["changePasswordStatus"] = "Password changed successfully";
                return RedirectToAction("PatientIndex");

            }
            TempData["changePasswordStatus"] = "Entered old password Doesnt match old password";
            return RedirectToAction("PatientIndex");
        }

        public ActionResult ViewProfile()
        {
            string CurrentLoginId = (string)Session["LoginId"];
            Patient p = ipatient.ViewDetails(CurrentLoginId);
            if (p != null) { return View(p); }
            return Content("Some Error Occured");
        }

        public ActionResult Edit(string id)
        {
            Patient patient = ipatient.Find(id);
            if (patient != null)
            {
                return View(patient);
            }
            return View("Error");
        }
        [HttpPost]
        public ActionResult Edit(Patient patient)
        {
            string patId = patient.Id;
            bool result = ipatient.Edit(patId, patient);
            if (result)
            {

                TempData["EditStatus"] = "Edited Details Successfully";
                return RedirectToAction("PatientIndex");
            }
            TempData["EditStatus"] = "OOPS! Can\\'t Edit Details";

            return RedirectToAction("PatientIndex");

        }

        public ActionResult ViewReport()
        {
            string currentPat = (string)Session["LoginId"];
            List<DiagnosisReport> list = ipatient.ViewReport(currentPat);
            return View(list);
        }



        public ActionResult Download(int id)
        {
            DiagnosisReport report = ipatient.FindReport(id);

            iTextSharp.text.Document document = new iTextSharp.text.Document();
            using (MemoryStream stream = new MemoryStream())
            {
                PdfWriter writer = PdfWriter.GetInstance(document, stream);
                document.Open();

                PdfPTable table = new PdfPTable(2);
                table.WidthPercentage = 100;



                iTextSharp.text.Font font = FontFactory.GetFont("Arial", 12, iTextSharp.text.Font.NORMAL, new iTextSharp.text.BaseColor(System.Drawing.Color.DarkBlue));

                table.AddCell(new PdfPCell(new Phrase("Report ID:", font)));
                table.AddCell(new PdfPCell(new Phrase(report.ReportId.ToString(), font)));

                table.AddCell(new PdfPCell(new Phrase("Appointment ID:", font)));
                table.AddCell(new PdfPCell(new Phrase(report.ApppointmentId.ToString(), font)));

                table.AddCell(new PdfPCell(new Phrase("Patient ID:", font)));
                table.AddCell(new PdfPCell(new Phrase(report.PatientId, font)));

                table.AddCell(new PdfPCell(new Phrase("Doctor ID:", font)));
                table.AddCell(new PdfPCell(new Phrase(report.DoctorId, font)));

                table.AddCell(new PdfPCell(new Phrase("Date:", font)));
                table.AddCell(new PdfPCell(new Phrase(report.Date.ToString(), font)));

                table.AddCell(new PdfPCell(new Phrase("Symptoms:", font)));
                table.AddCell(new PdfPCell(new Phrase(report.Symptoms, font)));

                table.AddCell(new PdfPCell(new Phrase("Advices:", font)));
                table.AddCell(new PdfPCell(new Phrase(report.Advices, font)));

                table.AddCell(new PdfPCell(new Phrase("Prescribed Medicines:", font)));
                table.AddCell(new PdfPCell(new Phrase(report.Prescribed_Medicines, font)));

                table.AddCell(new PdfPCell(new Phrase("Review Date:", font)));
                table.AddCell(new PdfPCell(new Phrase(report.ReviewDate.ToString(), font)));

                table.AddCell(new PdfPCell(new Phrase("Status:", font)));
                table.AddCell(new PdfPCell(new Phrase(report.status, font)));

                document.Add(table);

                document.Close();

                byte[] bytes = stream.ToArray();

                return File(bytes, "application/pdf", "Report_" + report.PatientId + "_" + report.Date + ".pdf");
            }
        }


        public ActionResult MissedAppointments()
        {
            string currentUser = (string)Session["LoginId"];
            List<Appointment> appointments = ipatient.GetMissedAppointments(currentUser);
            return View(appointments);
        }



        public ActionResult ViewImage()
        {
            string currentUserId = (string)Session["LoginId"];
            /*HospitalDbContext context = new HospitalDbContext();
            UserImage ui = context.UserImages.Find(currentUserId);
            string id = ui.ImagePath;
            var imagePath = Path.Combine(Server.MapPath("~/Content/Images/"), id);*/
            // return File(imagePath, "image/jpg");
            return View();
        }

        public ActionResult TransactionHistory()
        {
            string currentUser = (string)Session["LoginId"];
            List<Payment> list = ipatient.GetAllPayments(currentUser);
            return View(list);
        }

        public ActionResult DownloadTransaction(string id)
        {
            Payment payment = ipatient.FindPayment(id);

            // Create a new PDF document
            iTextSharp.text.Document document = new iTextSharp.text.Document();
            using (MemoryStream stream = new MemoryStream())
            {
                // Create a new PdfWriter object
                PdfWriter writer = PdfWriter.GetInstance(document, stream);
                document.Open();

                // Create a table with 2 columns
                PdfPTable table = new PdfPTable(2);
                table.WidthPercentage = 100;



                // Define a font
                iTextSharp.text.Font font = FontFactory.GetFont("Arial", 12, iTextSharp.text.Font.NORMAL, new iTextSharp.text.BaseColor(System.Drawing.Color.DarkBlue));

                // Add cells to the table
                table.AddCell(new PdfPCell(new Phrase("TransactionId ID:", font)));
                table.AddCell(new PdfPCell(new Phrase(payment.TransactionId.ToString(), font)));

                table.AddCell(new PdfPCell(new Phrase("Appointment ID:", font)));
                table.AddCell(new PdfPCell(new Phrase(payment.AppointmentId.ToString(), font)));

                table.AddCell(new PdfPCell(new Phrase("Patient ID:", font)));
                table.AddCell(new PdfPCell(new Phrase(payment.patientId, font)));

                table.AddCell(new PdfPCell(new Phrase("Doctor ID:", font)));
                table.AddCell(new PdfPCell(new Phrase(payment.Appointment.DoctorId, font)));

                table.AddCell(new PdfPCell(new Phrase("Date:", font)));
                table.AddCell(new PdfPCell(new Phrase(payment.TransactionDate.ToString(), font)));

                table.AddCell(new PdfPCell(new Phrase("AppointmentDate:", font)));
                table.AddCell(new PdfPCell(new Phrase(payment.Appointment.AppointmentDate.ToString(), font)));

                table.AddCell(new PdfPCell(new Phrase("Status:", font)));
                table.AddCell(new PdfPCell(new Phrase(payment.Status, font)));

                table.AddCell(new PdfPCell(new Phrase("Net Amount:", font)));
                table.AddCell(new PdfPCell(new Phrase(payment.NetAmount.ToString(), font)));



                // Add the table to the document
                document.Add(table);

                document.Close();

                // Convert the stream to a byte array
                byte[] bytes = stream.ToArray();

                // Return the PDF file for download
                return File(bytes, "application/pdf", payment.TransactionId + "_" + payment.patientId + "_" + payment.TransactionDate + ".pdf");
            }
        }


        public ActionResult SearchDoctors()
        {
            if (TempData["IsPost"] != null && (bool)TempData["IsPost"])
            {
                string specialization = (string)Session["Specialization"];
                List<Doctor> list = ipatient.SearchDoctors(specialization);
                return View(list);
                //return Content(list.Count().ToString());
            }
            return View();

        }
        [HttpPost]
        public ActionResult SearchDoctors(FormCollection frmc)
        {
            TempData["IsPost"] = true;

            string specialization = frmc["specialization"];
            Session.Add("Specialization", specialization);
            List<Doctor> list = ipatient.SearchDoctors(specialization);
            return View(list);
        }
        public ActionResult ViewDoctorProfile(string id)
        {
            HospitalDbContext context = new HospitalDbContext();
            TempData["IsPost"] = true;
            Doctor doctor = context.Doctors.Find(id);
            //return Content(id);
            return View(doctor);
        }

        public ActionResult DeletePatient(string id)
        {
            Session.Add("DeletablePatientId", id);
            return View();
        }
        [HttpPost]
        public ActionResult DeletePatient(FormCollection frmc) 
        {
            string id = (string)Session["DeletablePatientId"];
            bool b = ipatient.DeletePatient(id);
            if (b)
            {
                TempData["AccountDeleted"] = true;
                return RedirectToAction("PatientIndex","Patient");
            }
            TempData["AccountDeleted"] = false;

            return RedirectToAction("ViewProfile");
        }
    }
}