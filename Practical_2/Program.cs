using System;

namespace Practical_2
{
    class Employee
    {
        public int EID;
        public string name;
        public double basicSalary;
        public double netSalary;

        public void GetEmployee()
        {
            Console.Write("");
            Console.Write("Enter Employee ID: ");
            EID = Convert.ToInt32(Console.ReadLine());

            Console.Write("Enter Employee Name: ");
            name = Console.ReadLine();

            Console.Write("Enter Basic Salary: ");
            basicSalary = Convert.ToDouble(Console.ReadLine());

            netSalary = basicSalary; 
        }

        public virtual void CalculateSalary()
        {
            netSalary = basicSalary;
        }

        public void DisplayEmployee()
        {
            Console.WriteLine("");
            Console.WriteLine("-------------------------");
            Console.WriteLine("Employee Details");
            Console.WriteLine("-------------------------");
            Console.WriteLine("Employee ID: " + EID);
            Console.WriteLine("Employee Name: " + name);
            Console.WriteLine("Basic Salary: " + basicSalary);
            Console.WriteLine("Net Salary: " + netSalary);
        }
    }

    class FullTimeEmployee : Employee
    {
        public override void CalculateSalary()
        {
            double dba = basicSalary * 0.20;  
            double hr = basicSalary * 0.10; 

            netSalary = basicSalary + dba + hr;
            Console.WriteLine("Salary calculated.");
            Console.WriteLine("");
        }
    }

    class PartTimeEmployee : Employee
    {
        public override void CalculateSalary()
        {
            netSalary = basicSalary;
        }
    }

    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("1. Full Time Employee");
            Console.WriteLine("2. Part Time Employee");
            Console.Write("Enter Your Choice: ");


            int choice = Convert.ToInt32(Console.ReadLine());

            Employee emp;

            if (choice == 1)
            {
                emp = new FullTimeEmployee();
            }
            else if (choice == 2)
            {
                emp = new PartTimeEmployee();
            }
            else
            {
                Console.WriteLine("Invalid choice.");
                return;
            }

            emp.GetEmployee();
            emp.CalculateSalary();
            emp.DisplayEmployee();

            Console.ReadKey();
        }
    }
}