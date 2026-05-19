namespace HospitalDatabaseContext.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class HospitalM : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.Admins",
                c => new
                    {
                        AdminId = c.String(nullable: false, maxLength: 128),
                        AdminName = c.String(nullable: false),
                    })
                .PrimaryKey(t => t.AdminId);
            
            CreateTable(
                "dbo.Appointments",
                c => new
                    {
                        AppointmentId = c.Int(nullable: false, identity: true),
                        AppointmentDate = c.DateTime(nullable: false),
                        PatientId = c.String(nullable: false, maxLength: 128),
                        Disease = c.String(nullable: false),
                        DoctorId = c.String(nullable: false, maxLength: 128),
                        Status = c.String(nullable: false),
                    })
                .PrimaryKey(t => t.AppointmentId)
                .ForeignKey("dbo.Doctors", t => t.DoctorId, cascadeDelete: true)
                .ForeignKey("dbo.Patients", t => t.PatientId, cascadeDelete: true)
                .Index(t => t.PatientId)
                .Index(t => t.DoctorId);
            
            CreateTable(
                "dbo.Doctors",
                c => new
                    {
                        Id = c.String(nullable: false, maxLength: 128),
                        Name = c.String(nullable: false),
                        Specialization = c.String(nullable: false),
                        Doctorphone = c.String(nullable: false),
                        DoctorGender = c.String(nullable: false),
                        DoctorAge = c.Int(nullable: false),
                        HospitalId = c.Int(nullable: false),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Hospitals", t => t.HospitalId, cascadeDelete: true)
                .Index(t => t.HospitalId);
            
            CreateTable(
                "dbo.DiagnosisReports",
                c => new
                    {
                        ReportId = c.Int(nullable: false, identity: true),
                        PatientId = c.String(maxLength: 128),
                        DoctorId = c.String(maxLength: 128),
                        Date = c.DateTime(nullable: false),
                        Symptoms = c.String(nullable: false),
                        Advices = c.String(nullable: false),
                        Prescribed_Medicines = c.String(nullable: false),
                        ReviewDate = c.DateTime(nullable: false),
                        status = c.String(nullable: false),
                    })
                .PrimaryKey(t => t.ReportId)
                .ForeignKey("dbo.Doctors", t => t.DoctorId)
                .ForeignKey("dbo.Patients", t => t.PatientId)
                .Index(t => t.PatientId)
                .Index(t => t.DoctorId);
            
            CreateTable(
                "dbo.Patients",
                c => new
                    {
                        Id = c.String(nullable: false, maxLength: 128),
                        Name = c.String(nullable: false),
                        PatientAge = c.Int(nullable: false),
                        PatientGender = c.String(nullable: false),
                        PatientPhone = c.String(nullable: false),
                    })
                .PrimaryKey(t => t.Id);
            
            CreateTable(
                "dbo.Hospitals",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Name = c.String(nullable: false),
                        Address = c.String(nullable: false),
                        City = c.String(nullable: false),
                        State = c.String(nullable: false),
                    })
                .PrimaryKey(t => t.Id);
            
            CreateTable(
                "dbo.Logins",
                c => new
                    {
                        LoginId = c.String(nullable: false, maxLength: 128),
                        Password = c.String(),
                        Role = c.String(nullable: false),
                    })
                .PrimaryKey(t => t.LoginId);
            
            CreateTable(
                "dbo.Payments",
                c => new
                    {
                        TransactionId = c.String(nullable: false, maxLength: 128),
                        TransactionDate = c.DateTime(nullable: false),
                        patientId = c.String(nullable: false),
                        NetAmount = c.Double(nullable: false),
                        Status = c.String(nullable: false),
                    })
                .PrimaryKey(t => t.TransactionId);
            
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Appointments", "PatientId", "dbo.Patients");
            DropForeignKey("dbo.Appointments", "DoctorId", "dbo.Doctors");
            DropForeignKey("dbo.Doctors", "HospitalId", "dbo.Hospitals");
            DropForeignKey("dbo.DiagnosisReports", "PatientId", "dbo.Patients");
            DropForeignKey("dbo.DiagnosisReports", "DoctorId", "dbo.Doctors");
            DropIndex("dbo.DiagnosisReports", new[] { "DoctorId" });
            DropIndex("dbo.DiagnosisReports", new[] { "PatientId" });
            DropIndex("dbo.Doctors", new[] { "HospitalId" });
            DropIndex("dbo.Appointments", new[] { "DoctorId" });
            DropIndex("dbo.Appointments", new[] { "PatientId" });
            DropTable("dbo.Payments");
            DropTable("dbo.Logins");
            DropTable("dbo.Hospitals");
            DropTable("dbo.Patients");
            DropTable("dbo.DiagnosisReports");
            DropTable("dbo.Doctors");
            DropTable("dbo.Appointments");
            DropTable("dbo.Admins");
        }
    }
}
