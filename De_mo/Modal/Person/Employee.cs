using LTHDT.Modal;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LTHDT.Modal
{
    public class Employee : Person
    {
        private string employeecode;
        private EmployeePosition position;
        private double salary;
        private string username;
        private string hashpassword;
        public string EmployeeCode
        {
            get { return employeecode; }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Employee code cannot be empty.", nameof(EmployeeCode));
                employeecode = value;
            }
        }

        public EmployeePosition Position
        {
            get { return position; }
            set { position = value; }
        }

        public double Salary
        {
            get { return salary; }
            set
            {
                if (value < 0) throw new ArgumentOutOfRangeException(nameof(Salary), "Salary cannot be negative.");
                salary = value;
            }
        }

        public string Username
        {
            get { return username; }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Username cannot be empty.", nameof(Username));
                username = value;
            }
        }

        public string Password { get; set; }

        public string HashPassword
        {
            get { return hashpassword; }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Password cannot be empty.");
                Password = value;
                hashpassword = LinhTinh.Instance.stringhash(value); 
            }
        }


        public Employee() { }

        public Employee(int id, string name, DateTime age, Genders genders, string address, string phone, EmployeePosition position, string username, string password)
      : base(id, name, age, genders, address, phone)
        {

            this.Position = position;
            this.Username = username;
            this.HashPassword = password;

        }

        public Employee(int id, string name, DateTime age, Genders genders, string address, string phone,
                   string employeeCode, EmployeePosition position, double salary,
                   string username, string password, string email)
       : base(id, name, age, genders, address, phone)
        {
            this.EmployeeCode = employeeCode;
            this.Position = position;
            this.Salary = salary;
            this.Username = username;
            this.HashPassword = password;

        }

    }
}
