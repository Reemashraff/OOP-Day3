using System;

namespace OOPDay3
{
    public class Employee
    {
        public int ID { get; set; }
        public string Name { get; set; }

        private string gender;
        public string Gender
        {
            get { return gender; }
            set
            {
                if (value == "M" || value == "F")
                    gender = value;
                else
                    gender = "M";  
            }
        }

        public double Salary { get; set; }
        public HiringDate HireDate { get; set; }
        public SecurityLevel SecurityLevel { get; set; }

        public Employee(int id, string name, string gender, double salary, HiringDate hireDate, SecurityLevel securityLevel)
        {
            ID = id;
            Name = name;
            Gender = gender;
            Salary = salary;
            HireDate = hireDate;
            SecurityLevel = securityLevel;
        }

        public override string ToString()
        {
            return $"ID: {ID}\n" +
                   $"Name: {Name}\n" +
                   $"Gender: {(Gender == "M" ? "Male" : "Female")}\n" +
                   $"Security Level: {SecurityLevel}\n" +
                   $"Salary: {String.Format("{0:C}", Salary)}\n" +
                   $"Hire Date: {HireDate}";
        }
    }

    public class HiringDate
    {
        public int Day { get; set; }
        public int Month { get; set; }
        public int Year { get; set; }

        public HiringDate(int day, int month, int year)
        {
            Day = day;
            Month = month;
            Year = year;
        }

        public override string ToString()
        {
            return $"{Day}{Month}{Year}";
        }
    }

    public enum SecurityLevel
    {
        Guest,
        Developer,
        Secretary,
        DBA
    }
}
