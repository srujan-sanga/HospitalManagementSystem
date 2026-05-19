namespace HospitalDatabaseContext.Migrations
{
    using System;
    using System.Data.Entity;
    using System.Data.Entity.Migrations;
    using System.Linq;

    internal sealed class Configuration : DbMigrationsConfiguration<DatabaseLayer.DataBaseContext.HospitalDbContext>
    {
        public Configuration()
        {
            AutomaticMigrationsEnabled = false;
        }

        protected override void Seed(DatabaseLayer.DataBaseContext.HospitalDbContext context)
        {
            //  This method will be called after migrating to the latest version.

            //  You can use the DbSet<T>.AddOrUpdate() helper extension method
            //  to avoid creating duplicate seed data.
            context.Admins.Add(new CommonLayer.HospitalModels.Admin() { AdminId = "AdmHaran", AdminName = "Haran" });
            context.Logins.Add(new CommonLayer.HospitalModels.Login() { LoginId = "AdmHaran", Password = "Haran2005$", Role = "Admin" });
            context.Admins.Add(new CommonLayer.HospitalModels.Admin() { AdminId = "AdmSrujan", AdminName = "Srujan" });
            context.Logins.Add(new CommonLayer.HospitalModels.Login() { LoginId = "AdmSrujan", Password = "Srujansanga2002$", Role = "Admin" });
        }
    }
}
