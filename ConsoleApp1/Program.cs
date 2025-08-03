
using OOP_Day3;
using OOPDay3;
using System;

public enum SecurityLevel
{
    Guest,
    Developer,
    Secretary,
    DBA
}
public class Program
{
    public static void Main(string[] args)
    {
        Employee[] EmpArr = new Employee[3];
        //Error ???why
        //EmpArr[0] = new Employee(1, "Omar", "M", 15000, new HiringDate(10, 1, 2020), SecurityLevel.DBA);
        //EmpArr[1] = new Employee(2, "Laila", "F", 8000, new HiringDate(5, 6, 2021), SecurityLevel.Guest);
        //EmpArr[2] = new Employee(3, "Ali", "M", 17000, new HiringDate(15, 3, 2019), SecurityLevel.Developer); 

        foreach (Employee emp in EmpArr)
        {
            Console.WriteLine(emp);
        }


    }
}

