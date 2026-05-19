using System.Web.Mvc;
using Unity;
using Unity.Mvc5;
using InterfaceLayer;
using HospitalBusinessRepositoryLayer;

namespace HospitalsManagementSystem
{
    public static class UnityConfig
    {
        public static void RegisterComponents()
        {
			var container = new UnityContainer();

            // register all your components with the container here
            // it is NOT necessary to register your controllers

            container.RegisterType<IAdmin, AdminRepository>();
            container.RegisterType<IPatient, PatientRepository>();
            container.RegisterType<IDoctor, DoctorRepository>();



            DependencyResolver.SetResolver(new UnityDependencyResolver(container));
        }
    }
}