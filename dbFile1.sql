create database ChamberDB;
use ChamberDB;
drop database ChamberDB;
select * from doctor_details;
select name from sysObjects where type='U';
--sp_help Patients;
delete from Patients;
drop table _migrationhistory;
drop database ChamberDB;
select * from patients;
select * from patientsDataCopies;
delete from PatientsDataCopies;
select * from patient_status;
delete from patient_status;



select * from patient_status ps join patients p on p.Id = ps.PatientId;