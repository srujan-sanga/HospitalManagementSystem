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
	select * from Payments;
insert into Hospitals Values('Kims Saveera','Anantapur','Anantapur','Andhra')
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


select * from Logins;  
select * from UserImages;
delete from doctors where name='Mourya';
select * from Doctors;
select * from Logins where LoginId='ADOADOC524';
select * from Appointments where PatientId='';
select * from DiagnosisReports;
delete  from DiagnosisReports where DoctorId is null;

insert into UserImages values('ADOADOC241','default_profileImage.jpg');
insert into UserImages values('ADOADOC600','default_profileImage.jpg');
select * from Appointments where DoctorId='ADOADOC405' and Status != 'Report Generated';
select * from DoctorResignationLogs;
insert into Admins values('AdmSrujan','Srujan');
insert into Admins Values('AdminHaran','Haran');
insert into Logins values('AdmSrujan','Sangasai2002$','Admin',CONVERT(DATE, GETDATE()),0);
insert into Logins Values('AdmHaran','SangaHaran2005$','Admin',CONVERT(DATE, GETDATE()),0);
delete from Doctors where Id = 'Doc123'
delete from DoctorResignationLogs;
delete from Appointments;
select * from doctors;
delete from Logins Where LoginId like 'ADOADOC%';
delete from UserImages where ImageId like 'ADOADOC%';


create table Employee(id int not null,name varchar(30),jobtitle varchar(50))
insert into employee values(1,'srujan','555500')
insert into employee values(2,'srujan','26000')insert into employee values(3,'srujan','22000')
insert into employee values(4,'srujan','27000')insert into employee values(5,'srujan','30000')
insert into employee values(6,'srujan','25000')insert into employee values(7,'srujan','26700')
select max(jobtitle) from Employee
select * from Employee
select * from Employee where jobtitle = (select max(jobtitle) from Employee)
select max(jobtitle) 'i' from Employee order by i desc;
select top 4 * from Employee order by jobtitle desc;
select * from (select *,ROW_NUMBER() as row_num from Employee order by jobtitle desc) as hhhh where row_num=4;
update Logins set Password ='U3J1amFuc2FuZ2EyMDAyJA==' where Password='Sangasai2002$'
select * from Logins;