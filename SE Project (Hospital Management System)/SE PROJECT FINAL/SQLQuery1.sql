
create database HMS1
use HMS1
create table UserAccntch24
(
userid int identity Primary Key ,
firstname varchar(50) not null check(firstname>='a'And firstname<='z' And firstname>='A'And firstname<='Z' And  firstname NOT LIKE '%[^a-zA-Z]%'),

age int check(age<250) default 0,
adress varchar(500) not null,
email varchar (50) not null check( email LIKE '%@%'And(email LIKE '%hotmail.com%' OR email LIKE '%yahoo.com%' OR email LIKE '%outlook.com%' OR email LIKE '%gmail.com%') ) ,
 pass Varchar(50) not null  ,
phoneno varchar(11)  not null check(DATALENGTH(phoneno)=11 And phoneno like '03%' OR phoneno like '021%' ),
gender varchar(50) not null
);


create table DoctorsInfoch2
(
doctorid int identity Primary Key ,
doctorName varchar(50) not null ,
specialization varchar(200)  not null,
field varchar(200) not null,
timmings varchar(200)  default 0 not null,
dday varchar(50) not null,
email varchar (50) not null ,
fees int not null,
);

create table PatientHistory2
(
patienthistoryid int identity Primary Key ,
patientfirstname varchar(50) not null check(patientfirstname>='a'And patientfirstname<='z' And patientfirstname>='A'And patientfirstname<='Z' And  patientfirstname NOT LIKE '%[^a-zA-Z]%'),
patientlastname varchar(50)  not null Check(patientlastname>='a'And patientlastname<='z' And patientlastname>='A'And patientlastname<='Z' And  patientlastname NOT LIKE '%[^a-zA-Z]%'),
patienthage int check (patienthage<150) default 0,
patientweight int not null,
patientdisease varchar(500) not null ,

patientdiseasetimeperiod varchar(100) not null,
);


create table appointmentch12
(
appointmentid int identity Primary Key ,

 doctorid int foreign key References DoctorsInfoch2(doctorid)  ,
Uid int foreign key References  UserAccntch24 (userid) ,
);



create table patientsupportch13
(
Supportid int identity primary key,
userid int foreign key References  UserAccntch24 (userid) , 
query varchar(1000),


);
drop table patientsupportch13

create table billingch13
(
billid int identity primary key,
doctorid int foreign key References DoctorsInfoch2(doctorid) ,
useridid int foreign key References  UserAccntch24 (userid) ,


);







CREATE PROCEDURE 
doctorsinfo3
As
Begin
INSERT INTO DoctorsInfoch2 (doctorName, specialization, field, timmings, dday, email, fees)  VALUES    ('Dr John Smith', 'Cardiology', 'Heart Specialist', '2024-05-12 08:00:00', 'Monday', 'john.smith@example.com', 150);
End;
exec doctorsinfo3
select *from DoctorsInfoch2
create procedure insertion
as
Begin
INSERT INTO DoctorsInfoch2 (doctorName, specialization, field, timmings, dday, email, fees) 
VALUES 
    ('Dr. John Smith', 'Cardiology', 'Heart Specialist', '2024-05-12 08:00:00', 'Monday', 'john.smith@example.com', 150),
    ('Dr. Emily Johnson', 'Cardiology', 'Heart Specialist', '2024-05-12 09:00:00', 'Tuesday', 'emily.johnson@example.com', 150),
    ('Dr. Michael Brown', 'Cardiology', 'Heart Specialist', '2024-05-12 10:00:00', 'Wednesday', 'michael.brown@example.com', 150),
    ('Dr. David Wilson', 'Dermatology', 'Skin Specialist', '2024-05-12 08:00:00', 'Monday', 'david.wilson@example.com', 120),
    ('Dr. Sarah Martinez', 'Dermatology', 'Skin Specialist', '2024-05-12 09:00:00', 'Tuesday', 'sarah.martinez@example.com', 120),
    ('Dr. Jessica Anderson', 'Dermatology', 'Skin Specialist', '2024-05-12 10:00:00', 'Wednesday', 'jessica.anderson@example.com', 120),
    ('Dr. William Taylor', 'Neurology', 'Brain Specialist', '2024-05-12 08:00:00', 'Monday', 'william.taylor@example.com', 200),
    ('Dr. Olivia Garcia', 'Neurology', 'Brain Specialist', '2024-05-12 09:00:00', 'Tuesday', 'olivia.garcia@example.com', 200),
    ('Dr. Daniel Rodriguez', 'Neurology', 'Brain Specialist', '2024-05-12 10:00:00', 'Wednesday', 'daniel.rodriguez@example.com', 200),
    ('Dr. James Lopez', 'Orthopedics', 'Bone Specialist', '2024-05-12 08:00:00', 'Monday', 'james.lopez@example.com', 180),
    ('Dr. Mia Hernandez', 'Orthopedics', 'Bone Specialist', '2024-05-12 09:00:00', 'Tuesday', 'mia.hernandez@example.com', 180),
    ('Dr. Ethan Gonzales', 'Orthopedics', 'Bone Specialist', '2024-05-12 10:00:00', 'Wednesday', 'ethan.gonzales@example.com', 180),
    ('Dr. Benjamin Martinez', 'Ophthalmology', 'Eye Specialist', '2024-05-12 08:00:00', 'Monday', 'benjamin.martinez@example.com', 130),
    ('Dr. Charlotte King', 'Ophthalmology', 'Eye Specialist', '2024-05-12 09:00:00', 'Tuesday', 'charlotte.king@example.com', 130),
    ('Dr. Samuel Young', 'Ophthalmology', 'Eye Specialist', '2024-05-12 10:00:00', 'Wednesday', 'samuel.young@example.com', 130),
    ('Dr. Jacob Moore', 'Pediatrics', 'Child Specialist', '2024-05-12 08:00:00', 'Monday', 'jacob.moore@example.com', 100),
    ('Dr. Mia Lee', 'Pediatrics', 'Child Specialist', '2024-05-12 09:00:00', 'Tuesday', 'mia.lee@example.com', 100),
    ('Dr. Noah Clark', 'Pediatrics', 'Child Specialist', '2024-05-12 10:00:00', 'Wednesday', 'noah.clark@example.com', 100);
	end;
	go
	create trigger hmsinfo on appointmentch12
	After insert,update,delete,
	As
	Begin
	print 'all operation are done successfully'
	End
	
