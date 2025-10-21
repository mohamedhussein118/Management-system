create database Management_system11
use Management_system11

-- Recommended table structure with specified lengths
CREATE TABLE users
(
    Id int Primary Key identity (1,1),
    Name nvarchar(100) not null,
    Password nvarchar(255) not null,
    Email nvarchar(255) not null unique,
    Role nvarchar(50)
);
create table tasks
(

	Id int Primary Key  ,
	Title nvarchar(50)  not null,
	Description nvarchar(max) not null,
	Status nvarchar(15) not null,
    EmployeeId int FOREIGN KEY REFERENCES users(Id)
);




INSERT INTO users (Name, Password, Email, Role) VALUES 
('mohamedhussein', 'password123', 'mohamed@email.com', 'admin'),
('Seif', '12345', 'moo@email.com', 'employee')

go
select* from users