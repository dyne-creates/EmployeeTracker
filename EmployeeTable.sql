CREATE DATABASE CompanyDB;
USE CompanyDB;

CREATE TABLE employees(
employee_id INT AUTO_INCREMENT primary key,
full_name VARCHAR(100) not null,
position varchar(50),
email varchar(100) 
);

INSERT INTO employees (full_name, position, email) VALUES
('John Santos', 'Database Engineer', 'john@email.com'),
('Paul Kenedy', 'Database Administrator', 'kenedy@email.com'),
('Ann Gaudia', 'Software Engineer', 'ann@email.com'),
('Sam Fernandez', 'Information Desk', 'sam@email.com'),
('Mean Humble', 'Data Analyst', 'mean@email.com'),
('Mara Ana', 'Project Manager', 'mara@email.com');

SELECT * FROM employees;