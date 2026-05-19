using HospitalBusinessRepositoryLayer;
using InterfaceLayer;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Services;

namespace HospitalWebServiceLayer
{
    /// <summary>
    /// Summary description for PasswordService
    /// </summary>
    [WebService(Namespace = "http://tempuri.org/")]
    [WebServiceBinding(ConformsTo = WsiProfiles.BasicProfile1_1)]
    [System.ComponentModel.ToolboxItem(false)]
    // To allow this Web Service to be called from script, using ASP.NET AJAX, uncomment the following line. 
    // [System.Web.Script.Services.ScriptService]
    public class PasswordService : System.Web.Services.WebService
    {

        [WebMethod]
        public bool passwordUpdateStatus(string PatientId, string newPassword, string oldPassword)
        {
            IPatient pr = new PatientRepository();
            bool result = pr.ChangePatientPassword(PatientId, newPassword, oldPassword);
            return result;
        }
    }
}
