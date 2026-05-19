use master;
create database HospitalDb;
drop database hospitalcon;
select * from sysObjects where type='U';
select * from Admins;
select * from Logins;
select * from Patients;
delete from Patients where PatientGender='Male' or PatientGender='Female';
delete from Logins where Role ='Patient';
insert into Logins values('sfff','Sangasai2002$','Patient','',2)
update Logins set LoginCount = 1 where Password = 'Srujan@123'

select * from Doctors;
select * from Hospitals;
	select * from Appointments;
insert into Hospitals Values('Kims Saveera','Banglore','Banglore','Karnataka')
insert into Doctors Values('Doc123','Srujan','Dentist','7993500389','Male',22,1);
update Appointments set AppointmentDate='2024-12-04' where DoctorId ='Doc123';
select * from Appointments;
insert into Doctors Values('Doc126','Haran','Cardiologist','7993500389','Male',22,1);

insert into Doctors Values('Doc141','Mourya','Dentist','7993500389','Male',22,1);
delete from Appointments where DoctorId ='Doc123';
update Appointments set Disease ='Tooth Decay,Dentist' where DoctorId= 'Doc123';

insert into Appointments values(CONVERT(DATE, GETDATE()),'ADOAPAT21806','Tooth Decay,Dentist','Doc124','confirmed','3 PM to 4 PM');
insert into Appointments values(CONVERT(DATE, GETDATE()),'ADOAPAT19114','Tooth Decay,Dentist','Doc126','confirmed');
insert into Appointments values(DateTime.Now,'ADOAPAT2019','Tooth Decay','Doc123','confirmed');
delete from Appointments where Status='confirmed';
select * from Appointments;

delete from Appointments;
delete from Doctors where Id ='Doc123';

update Logins set LoginCount = 1 where Role = 'Admin';


select * from Logins;   ADOADOC151
select * from UserImages;
delete from doctors;
select * from Doctors;
select * from Logins where LoginId='ADOADOC405';
select * from Appointments where PatientId='';