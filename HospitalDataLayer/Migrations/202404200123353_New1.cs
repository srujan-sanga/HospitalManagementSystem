namespace HospitalDataLayer.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class New1 : DbMigration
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
                        TimeSlot = c.String(nullable: false),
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
                        ApppointmentId = c.Int(nullable: false),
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
                .ForeignKey("dbo.Doctors", t => t.DoctorId, cascadeDelete: true)
                .ForeignKey("dbo.Patients", t => t.PatientId, cascadeDelete: true)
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
                "dbo.Payments",
                c => new
                    {
                        TransactionId = c.String(nullable: false, maxLength: 128),
                        TransactionDate = c.DateTime(nullable: false),
                        patientId = c.String(nullable: false),
                        AppointmentId = c.Int(nullable: false),
                        NetAmount = c.Double(nullable: false),
                        Status = c.String(nullable: false),
                    })
                .PrimaryKey(t => t.TransactionId)
                .ForeignKey("dbo.Appointments", t => t.AppointmentId, cascadeDelete: true)
                .Index(t => t.AppointmentId);
            
            CreateTable(
                "dbo.DoctorResignationLogs",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        DoctorId = c.String(),
                        DoctorName = c.String(),
                        Reason = c.String(),
                        Specialization = c.String(),
                        Status = c.String(),
                    })
                .PrimaryKey(t => t.Id);
            
            CreateTable(
                "dbo.Logins",
                c => new
                    {
                        LoginId = c.String(nullable: false, maxLength: 128),
                        Password = c.String(),
                        Role = c.String(nullable: false),
                        CreatedAt = c.DateTime(),
                        LoginCount = c.Int(),
                    })
                .PrimaryKey(t => t.LoginId);
            
            CreateTable(
                "dbo.UserImages",
                c => new
                    {
                        ImageId = c.String(nullable: false, maxLength: 128),
                        ImagePath = c.String(),
                    })
                .PrimaryKey(t => t.ImageId);
            
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Payments", "AppointmentId", "dbo.Appointments");
            DropForeignKey("dbo.Appointments", "PatientId", "dbo.Patients");
            DropForeignKey("dbo.Appointments", "DoctorId", "dbo.Doctors");
            DropForeignKey("dbo.Doctors", "HospitalId", "dbo.Hospitals");
            DropForeignKey("dbo.DiagnosisReports", "PatientId", "dbo.Patients");
            DropForeignKey("dbo.DiagnosisReports", "DoctorId", "dbo.Doctors");
            DropIndex("dbo.Payments", new[] { "AppointmentId" });
            DropIndex("dbo.DiagnosisReports", new[] { "DoctorId" });
            DropIndex("dbo.DiagnosisReports", new[] { "PatientId" });
            DropIndex("dbo.Doctors", new[] { "HospitalId" });
            DropIndex("dbo.Appointments", new[] { "DoctorId" });
            DropIndex("dbo.Appointments", new[] { "PatientId" });
            DropTable("dbo.UserImages");
            DropTable("dbo.Logins");
            DropTable("dbo.DoctorResignationLogs");
            DropTable("dbo.Payments");
            DropTable("dbo.Hospitals");
            DropTable("dbo.Patients");
            DropTable("dbo.DiagnosisReports");
            DropTable("dbo.Doctors");
            DropTable("dbo.Appointments");
            DropTable("dbo.Admins");
        }
    }
}
